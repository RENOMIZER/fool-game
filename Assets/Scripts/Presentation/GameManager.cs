using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	private static WaitForSeconds _waitForSeconds1 = new(1);
	[SerializeField] private List<GamblerController> gamblerScripts;
	[SerializeField] private UIController uiController;
	[SerializeField] private DebugUIController debugUIController;
	[SerializeField] private GameOverUIController gameOverUIController;
	[SerializeField] private TableController tableController;
	[SerializeField] private AnimationOrchestrator animationOrchestrator;
	[SerializeField] private Collider cardsCollider;
	[SerializeField] private Light mainLight;
	[SerializeField] private DecalController decalController;

	[SerializeField] private AudioController audioController;

	[SerializeField] public Dictionary<Card, GameObject> spawnedCards = new();

	private GameController gameController;
	private AudioClip[] lightOnAudio;
	private AudioClip[] cardsAudio;
	private AudioClip[] selectAudio;

	private void Awake()
	{
		lightOnAudio = Resources.LoadAll<AudioClip>("Sfx/LightOn");
		cardsAudio = Resources.LoadAll<AudioClip>("Sfx/Cards");
		selectAudio = Resources.LoadAll<AudioClip>("Sfx/Select");
	}

	private void Start()
	{
		InitializeGame();
	}

	private void Update()
	{
		if (gameController == null || gameController.gamblers.Count == 0) return;

		int currentTurn = gameController.PlayerTurn;
		if (gameController.gamblers.Count > currentTurn)
		{
			var activeGambler = gameController.gamblers[currentTurn];
			if (animationOrchestrator != null && !animationOrchestrator.isAnimationPlaying && !activeGambler.IsAllowed)
			{
				activeGambler.IsAllowed = true;
			}
		}
	}

	private void InitializeGame()
	{
		gameController = new GameController();

		uiController?.Init(gameController);

		List<IGamblerController> igamblers = new();
		foreach (var gambler in gamblerScripts)
		{
			gambler.Init(gameController, audioController);
			igamblers.Add(gambler);
		}

		if (debugUIController != null)
		{
			debugUIController.OnNewGameRequested -= InitializeGame;
			debugUIController.OnNewGameRequested += InitializeGame;
			debugUIController.OnGameOverRequested -= ShowGameOver;
			debugUIController.OnGameOverRequested += ShowGameOver;
			debugUIController.OnRestartRequested -= HandleRestartRequested;
			debugUIController.OnRestartRequested += HandleRestartRequested;
		}

		gameController.OnTrumpAssigned += HandleTrumpAssigned;
		gameController.OnTurnChanged += HandleTurnChanged;
		gameController.OnCardsMovedToTable += HandleCardsMovedToTable;
		gameController.OnCardsBeaten += HandleCardsBeaten;
		gameController.OnCardsTaken += HandleCardsTaken;
		gameController.OnDeckCountChanged += HandleDeckCountChanged;
		gameController.OnPlayersCountChanged += HandlePlayersCountChanged;
		gameController.OnGameOver += HandleGameOver;
		gameController.OnPlayerLeave += HandlePlayerLeave;

		LightsOff(true);

		decalController.ClearDecal();

		animationOrchestrator.StopAllAnimations();
		tableController.PlayStateImmediate("Base Layer.StayDown");

		animationOrchestrator.Enqueue(LightsOnAndWait);
		animationOrchestrator.Enqueue(() => tableController.PlayStateAndWait("Base Layer.SlideUp"));
		animationOrchestrator.Enqueue(() => tableController.PlayStateAndWait("Base Layer.StayUp"));

		gameController.InitiateGame(igamblers);
	}

	private void OnDestroy()
	{
		if (gameController != null)
		{
			gameController.OnTrumpAssigned -= HandleTrumpAssigned;
			gameController.OnTurnChanged -= HandleTurnChanged;
			gameController.OnCardsMovedToTable -= HandleCardsMovedToTable;
			gameController.OnCardsBeaten -= HandleCardsBeaten;
			gameController.OnCardsTaken -= HandleCardsTaken;
			gameController.OnDeckCountChanged -= HandleDeckCountChanged;
			gameController.OnPlayersCountChanged -= HandlePlayersCountChanged;
			gameController.OnGameOver -= HandleGameOver;
			gameController.OnPlayerLeave -= HandlePlayerLeave;
		}
	}

	private void HandleTrumpAssigned(Card trumpCard)
	{
		Debug.Log($"Assigned {trumpCard.Price} of {trumpCard.Suit}s as trump card");

		animationOrchestrator.Enqueue(() => decalController.SetDecal(trumpCard.Suit));

		debugUIController?.UpdateTrump($"{trumpCard.Price} of {trumpCard.Suit}s");
	}

	private void HandleTurnChanged(string playerName, int turnIndex)
	{
		Debug.Log($"Player {playerName} ({turnIndex}) turn");

		debugUIController?.UpdateTurn(playerName, turnIndex);
	}

	private void HandleDeckCountChanged(List<Card> deck)
	{
		debugUIController?.UpdateDeck(deck);
	}

	private void HandlePlayersCountChanged(int count)
	{
		Debug.Log($"{count} player's left");

		debugUIController?.UpdateLeft(count);
	}

	private void HandlePlayerLeave()
	{
		// audioSource.PlayOneShot(lightOnAudio[UnityEngine.Random.Range(0, 3)]);
		audioController.PlayLightOn();
	}

	private void HandleGameOver(string name)
	{
		debugUIController?.UpdateLeft(0);

		Debug.Log($"Game Over! Fool: {name}");

		// audioSource.PlayOneShot(lightOnAudio[UnityEngine.Random.Range(0, 3)]);
		audioController.PlayLightOn();

		List<Func<IEnumerator>> actionQueue = new();
		foreach (var kpv in spawnedCards)
		{
			Debug.Log(kpv.Value);
			actionQueue.Add(() => BurnCardAndWait(kpv.Value.GetComponent<CardAppearance>(), 5));
		}
		animationOrchestrator.EnqueueParallel(actionQueue);

		animationOrchestrator.Enqueue(() =>
		{
			foreach (var kpv in spawnedCards) Destroy(kpv.Value);
			spawnedCards.Clear();
		});

		int foolIndex = gamblerScripts.FindIndex(g => g.Name == name);
		IGamblerController fool = gamblerScripts[foolIndex];

		if (name != "Player")
		{
			animationOrchestrator.Enqueue(() => StartNewGame(fool, foolIndex));
			return;
		}

		ShowGameOver();
	}

	private void HandleCardsMovedToTable(List<Card> cards, IGamblerController gambler)
	{
		debugUIController.AddAttack(cards);

		List<Func<IEnumerator>> actionQueue = new();
		Vector3 randomPoint = ColliderUtility.GetRandomClosestFlatPoint(cardsCollider, gambler.GameObject);

		int idx = 0;
		foreach (var gamblerScript in gamblerScripts)
		{
			foreach (var card in cards)
			{
				if (gamblerScript.SpawnedCards.ContainsKey(card))
				{
					GameObject cardObj = gamblerScript.SpawnedCards[card];
					gamblerScript.SpawnedCards.Remove(card);
					spawnedCards.Add(card, cardObj);

					Debug.Log($"Moving {cardObj.name} to table");

					actionQueue.Add(() => MoveCardAndWait(
						cardObj.GetComponent<CardMovement>(),
						targetRotation: gambler.GameObject.transform.rotation.RandomEulerOffset(0, 0, -10f, 10f, 0, 0),
						targetPosition: randomPoint.RandomOffset(-0.05f, 0.05f, 0.00001f * idx, 0.0001f * idx, -0.05f, 0.05f)
						));

					idx++;
				}
			}
		}

		animationOrchestrator.EnqueueParallel(actionQueue);
	}

	private void HandleCardsBeaten(List<Card> cards)
	{
		Debug.Log("Beating cards");

		debugUIController.ClearAttack();

		List<Func<IEnumerator>> actionQueue = new();
		foreach (var kpv in spawnedCards)
		{
			actionQueue.Add(() => BurnCardAndWait(kpv.Value.GetComponent<CardAppearance>()));
		}

		Debug.Log("Burning spawned cards");
		animationOrchestrator.EnqueueParallel(actionQueue);

		animationOrchestrator.Enqueue(() =>
		{
			foreach (var kpv in spawnedCards)
			{
				Destroy(kpv.Value);
			}

			spawnedCards.Clear();
		});
	}

	private void HandleCardsTaken(List<Card> cards, IGamblerController gambler)
	{
		Debug.Log("Taking cards");

		debugUIController.ClearAttack();

		List<Func<IEnumerator>> actionQueue = new();
		foreach (var kvp in spawnedCards)
		{
			GameObject cardObj = kvp.Value;
			actionQueue.Add(() => MoveCardAndWait(
				cardObj.GetComponent<CardMovement>(),
				targetRotation: gambler.HandPivot.rotation,
				targetPosition: gambler.HandPivot.position
				));
		}

		animationOrchestrator.EnqueueParallel(actionQueue);

		animationOrchestrator.Enqueue(() =>
		{
			foreach (var cardObj in spawnedCards.Values)
			{
				if (cardObj != null) Destroy(cardObj);
			}
			spawnedCards.Clear();
		});
	}

	private void HandleRestartRequested()
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	private IEnumerator MoveCardAndWait(CardMovement card, Vector3? targetPosition = null, Quaternion? targetRotation = null)
	{
		// audioSource.PlayOneShot(cardsAudio[UnityEngine.Random.Range(0, 7)]);
		audioController.PlayCardMove();

		card.MoveWorld(position: targetPosition, rotation: targetRotation);

		yield return new WaitUntil(() => !card.IsMoving);
	}

	private IEnumerator BurnCardAndWait(CardAppearance card, float duration = 1)
	{
		card.Burn(duration);

		yield return new WaitUntil(() => !card.IsBurning);
	}

	private void LightsOff(bool muted)
	{
		mainLight.enabled = false;

		// audioSource.Stop();
		audioController.StopAllAudio();

		// if (!muted) audioSource.PlayOneShot(Resources.Load<AudioClip>("Sfx/MultipleLightsOn"));
		if (!muted) audioController.PlayMultipleLightsOn();

		foreach (IGamblerController gambler in gamblerScripts) gambler.LightOff();
	}

	private IEnumerator LightsOnAndWait()
	{
		mainLight.enabled = true;

		// audioSource.PlayOneShot(lightOnAudio[UnityEngine.Random.Range(0, 3)]);
		audioController.PlayLightOn();

		// audioSource.clip = Resources.Load<AudioClip>("Sfx/LightHum");
		// audioSource.loop = true;
		// audioSource.volume = 0.1f;
		// audioSource.Play();
		audioController.SetLightHumVolume(0.1f);
		audioController.StartLightHum();

		yield return _waitForSeconds1;

		foreach (IGamblerController gambler in gamblerScripts) gambler.LightOn();
		// audioSource.PlayOneShot(Resources.Load<AudioClip>("Sfx/MultipleLightsOn"));
		audioController.PlayMultipleLightsOn();

		// audioSource.volume = 0.25f;
		audioController.SetLightHumVolume(0.25f);

		yield return _waitForSeconds1;
	}

	private IEnumerator StartNewGame(IGamblerController fool, int foolIndex)
	{
		yield return _waitForSeconds1;

		LightsOff(false);

		gamblerScripts.RemoveAt(foolIndex);

		Destroy(fool.GameObject);

		yield return _waitForSeconds1;

		if (gamblerScripts.Count > 1)
		{
			InitializeGame();
			yield break;
		}

		gamblerScripts[0].LightOn();
		// audioSource.PlayOneShot(lightOnAudio[UnityEngine.Random.Range(0, 3)]);
		audioController.PlayLightOn();

		ShowGameEnd();
	}

	private void ShowGameOver()
	{
		Debug.Log("Game over! You are the fool");

		animationOrchestrator.Enqueue(() => gameOverUIController.FadeInTint());
		animationOrchestrator.Enqueue(() => gameOverUIController.ShowGameOverBackdrop(0.2f));
		animationOrchestrator.Enqueue(() => SceneManager.LoadScene("GameOver"));
	}

	private void ShowGameEnd()
	{

		Debug.Log("Game over! No oppenents left");
	}
}
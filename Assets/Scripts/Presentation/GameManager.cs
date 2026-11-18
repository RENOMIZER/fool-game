using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameManager : MonoBehaviour
{
	private static WaitForSeconds _waitForSeconds1 = new(1);
	[SerializeField] private List<GamblerScript> gamblerScripts;
	[SerializeField] private UIController uiController;
	[SerializeField] private TableController tableView;
	[SerializeField] private AnimationOrchestrator animationOrchestrator;
	[SerializeField] private DebugUIController debugUIController;
	[SerializeField] private Collider cardsCollider;
	[SerializeField] private Light mainLight;
	[SerializeField] private Light[] playersLight;
	[SerializeField] private SuitDecalController suitDecal;

	[SerializeField] private AudioSource audioSource;

	[SerializeField] public Dictionary<Card, GameObject> spawnedCards = new();

	private GameController _gameController;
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
		if (_gameController == null || _gameController.gamblers.Count == 0) return;

		int currentTurn = _gameController.PlayerTurn;
		if (_gameController.gamblers.Count > currentTurn)
		{
			var activeGambler = _gameController.gamblers[currentTurn];
			if (animationOrchestrator != null && !animationOrchestrator.isAnimationPlaying && !activeGambler.IsAllowed)
			{
				activeGambler.IsAllowed = true;
			}
		}
	}

	private void InitializeGame()
	{
		_gameController = new GameController();

		uiController?.Init(_gameController);

		List<IGambler> igamblers = new();
		foreach (var gambler in gamblerScripts)
		{
			gambler.InitController(_gameController);
			igamblers.Add(gambler);
		}

		// Debug.Log("Destroying spawned cards");
		// foreach (var cardObj in spawnedCards.Values) Destroy(cardObj);
		// spawnedCards.Clear();

		if (debugUIController != null)
		{
			debugUIController.OnNewGameRequested -= InitializeGame;
			debugUIController.OnNewGameRequested += InitializeGame;
		}

		_gameController.OnTrumpAssigned += HandleTrumpAssigned;
		_gameController.OnTurnChanged += HandleTurnChanged;
		_gameController.OnCardsMovedToTable += HandleCardsMovedToTable;
		_gameController.OnCardsBeaten += HandleCardsBeaten;
		_gameController.OnCardsTaken += HandleCardsTaken;
		_gameController.OnDeckCountChanged += HandleDeckCountChanged;
		_gameController.OnPlayersCountChanged += HandlePlayersCountChanged;
		_gameController.OnGameOver += HandleGameOver;
		_gameController.OnPlayerLeave += HandlePlayerLeave;
		_gameController.OnHumanCardSelected += HandlePlayerSelect;

		LightsOff(true);

		suitDecal.ClearDecal();

		animationOrchestrator.StopAllAnimations();
		tableView.PlayStateImmediate("Base Layer.StayDown");

		animationOrchestrator.Enqueue(LightsOnAndWait);
		animationOrchestrator.Enqueue(() => tableView.PlayStateAndWait("Base Layer.SlideUp"));
		animationOrchestrator.Enqueue(() => tableView.PlayStateAndWait("Base Layer.StayUp"));

		_gameController.InitiateGame(igamblers);
	}

	private void OnDestroy()
	{
		if (_gameController != null)
		{
			_gameController.OnTrumpAssigned -= HandleTrumpAssigned;
			_gameController.OnTurnChanged -= HandleTurnChanged;
			_gameController.OnCardsMovedToTable -= HandleCardsMovedToTable;
			_gameController.OnCardsBeaten -= HandleCardsBeaten;
			_gameController.OnCardsTaken -= HandleCardsTaken;
			_gameController.OnDeckCountChanged -= HandleDeckCountChanged;
			_gameController.OnPlayersCountChanged -= HandlePlayersCountChanged;
			_gameController.OnGameOver -= HandleGameOver;
			_gameController.OnPlayerLeave -= HandlePlayerLeave;
			_gameController.OnHumanCardSelected -= HandlePlayerSelect;
		}
	}

	private void HandleTrumpAssigned(Card trumpCard)
	{
		Debug.Log($"Assigned {trumpCard.Price} of {trumpCard.Suit}s as trump card");

		animationOrchestrator.Enqueue(() => suitDecal.SetDecal(trumpCard.Suit));

		debugUIController?.UpdateTrump($"{trumpCard.Price} of {trumpCard.Suit}s");
	}

	private void HandleTurnChanged(string playerName, int turnIndex)
	{
		Debug.Log($"Player {playerName} ({turnIndex}) turn");

		if (debugUIController != null)
			debugUIController.UpdateTurn(playerName, turnIndex);
	}

	private void HandleDeckCountChanged(List<Card> deck)
	{
		if (debugUIController != null)
			debugUIController.UpdateDeck(deck);
	}

	private void HandlePlayersCountChanged(int count)
	{
		Debug.Log($"{count} player's left");

		if (debugUIController != null)
			debugUIController.UpdateLeft(count);
	}

	private void HandlePlayerLeave()
	{
		audioSource.PlayOneShot(lightOnAudio[UnityEngine.Random.Range(0, 3)]);
	}

	private void HandlePlayerSelect()
	{
		audioSource.PlayOneShot(selectAudio[UnityEngine.Random.Range(0, 2)]);
	}

	private void HandleGameOver(int foolIndex, string name)
	{
		debugUIController?.UpdateLeft(0);

		Debug.Log($"Game Over! Fool index: {foolIndex} ({name})");

		audioSource.PlayOneShot(lightOnAudio[UnityEngine.Random.Range(0, 3)]);

		List<Func<IEnumerator>> actionQueue = new();
		foreach (var kpv in spawnedCards)
		{
			actionQueue.Add(() => BurnCardAndWait(kpv.Value.GetComponent<CardAppearance>(), 5));
		}

		animationOrchestrator.EnqueueParallel(actionQueue);

		animationOrchestrator.Enqueue(() =>
		{
			foreach (var kpv in spawnedCards) Destroy(kpv.Value);
			spawnedCards.Clear();
		});

		if (name != "Player")
		{
			animationOrchestrator.Enqueue(() => StartNewGame(name));
			return;
		}

		ShowGameOver();
	}

	private void HandleCardsMovedToTable(List<Card> cards, GamblerScript gambler)
	{
		debugUIController.AddAttack(cards);

		List<Func<IEnumerator>> actionQueue = new();
		Vector3 randomPoint = ColliderUtility.GetRandomClosestFlatPoint(cardsCollider, gambler.gameObject);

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
						targetRotation: gambler.transform.rotation.RandomEulerOffset(0, 0, -10f, 10f, 0, 0),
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

	private void HandleCardsTaken(List<Card> cards, GamblerScript gambler)
	{
		Debug.Log("Taking cards");

		debugUIController.ClearAttack();

		List<Func<IEnumerator>> actionQueue = new();
		foreach (var kvp in spawnedCards)
		{
			GameObject cardObj = kvp.Value;
			actionQueue.Add(() => MoveCardAndWait(
				cardObj.GetComponent<CardMovement>(),
				targetRotation: gambler.handPivot.rotation,
				targetPosition: gambler.handPivot.position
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

	private IEnumerator MoveCardAndWait(CardMovement card, Vector3? targetPosition = null, Quaternion? targetRotation = null)
	{
		audioSource.PlayOneShot(cardsAudio[UnityEngine.Random.Range(0, 7)]);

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

		audioSource.Stop();

		if (!muted) audioSource.PlayOneShot(Resources.Load<AudioClip>("Sfx/MultipleLightsOn"));

		foreach (Light light in playersLight)
		{
			light.enabled = false;
			light.color = new Color(1f, 0.9451f, 0.8902f);
			light.intensity = 5;
		}
	}

	private IEnumerator LightsOnAndWait()
	{
		mainLight.enabled = true;

		audioSource.PlayOneShot(lightOnAudio[UnityEngine.Random.Range(0, 3)]);

		audioSource.clip = Resources.Load<AudioClip>("Sfx/LightHum");
		audioSource.loop = true;
		audioSource.volume = 0.1f;
		audioSource.Play();

		yield return _waitForSeconds1;

		foreach (Light light in playersLight) light.enabled = true;
		audioSource.PlayOneShot(Resources.Load<AudioClip>("Sfx/MultipleLightsOn"));

		audioSource.volume = 0.25f;

		yield return _waitForSeconds1;
	}

	private IEnumerator StartNewGame(string name)
	{
		yield return _waitForSeconds1;

		LightsOff(false);

		int foolIndex = gamblerScripts.FindIndex(g => g.Name == name);

		Destroy(gamblerScripts[foolIndex].gameObject);

		gamblerScripts.RemoveAt(foolIndex);

		yield return _waitForSeconds1;

		if (gamblerScripts.Count > 1)
		{
			InitializeGame();
			yield break;
		}

		playersLight[0].enabled = true;
		audioSource.PlayOneShot(lightOnAudio[UnityEngine.Random.Range(0, 3)]);

		ShowGameEnd();
	}

	private void ShowGameOver()
	{

	}

	private void ShowGameEnd()
	{
		Debug.Log("Game over! No oppenents left");
	}
}
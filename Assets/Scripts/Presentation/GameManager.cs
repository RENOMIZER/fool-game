using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	private static WaitForSeconds _waitForSeconds1 = new(1);
	[SerializeField] private List<GamblerController> gamblerScripts;
	[SerializeField] private UIController uiController;
	[SerializeField] private DebugUIController debugUIController;
	[SerializeField] private PauseUIController pauseUIController;
	[SerializeField] private TableController tableController;
	[SerializeField] private TextBoxController textBoxController;
	[SerializeField] private AnimationOrchestrator animationOrchestrator;
	[SerializeField] private Collider cardsCollider;
	[SerializeField] private Light mainLight;
	[SerializeField] private DecalController decalController;
	[SerializeField] private AudioController audioController;

	[SerializeField] public Dictionary<Card, GameObject> spawnedCards = new();

	private GameController gameController;
	private readonly List<string[]> gameOverLines = new()
	{
		new[] {
			"Final round. You were so close, yet you weren't the Fortune's favourite.",
			"As always...",
			"Follow here, please. Don't resist, it won't help"
		},
		new[] {
			"The second player leaves the game.",
			"Once again, that's just the way the game is.",
			"Let us go, your punishment awaits."
		},
		new[] {
			"Looks like we've got a first loser.",
			"Nothing to worry about, that's how the game is.",
			"Now, let's go."
		}
	};

	private void Start()
	{
		if (CrossSceneCommunicator.gameState != null && CrossSceneCommunicator.isLoadRequested)
		{
			CrossSceneCommunicator.isLoadRequested = false;
			LoadGame(CrossSceneCommunicator.gameState);
			return;
		}

		animationOrchestrator.HaltAnimations(true);
		uiController.ShowBlackScreen(true);

		textBoxController.EnqueueText(
			"The rules are simple.",
			"Choose any card to attack. You can choose multiple cards if they are of the same price.",
			"To defend choose a card of the same suit but of the higher price than the one you want to beat.",
			"You must beat all the cards.",
			"If you can't, you are obliged to take the cards off the table into your hand.",
			"You also can transfer cards instead of defending, by choosing the card of the same price as the ones of the table.",
			"Your goal is to get rid of all the cards on your hands.",
			"The last person with cards - loses."
		);

		animationOrchestrator.Enqueue(() => uiController.ShowBlackScreen(false));
		animationOrchestrator.Enqueue(() => textBoxController.EnqueueText("Have fun."));

		InitializeGame();
	}

	private void Update()
	{
		if (gameController == null || gameController.gamblers.Count == 0) return;

		int currentTurn = gameController.PlayerTurn;
		if (gameController.gamblers.Count > currentTurn)
		{
			var activeGambler = gameController.gamblers[currentTurn];
			if (animationOrchestrator != null && !animationOrchestrator.IsAnimationHalted && !animationOrchestrator.IsAnimationPlaying && !activeGambler.IsAllowed)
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

		AssignHandlers();

		LightsOff(muted: true);
		decalController.ClearDecal();

		tableController.PlayStateImmediate("Base Layer.StayDown");

		animationOrchestrator.Enqueue(() => LightsOnAndWait());
		animationOrchestrator.Enqueue(() => tableController.PlayStateAndWait("Base Layer.SlideUp"));
		animationOrchestrator.Enqueue(() => tableController.PlayStateAndWait("Base Layer.StayUp"));

		gameController.InitiateGame(igamblers);
	}

	private void LoadGame(GameStateDto dto)
	{
		gameController = new GameController();

		uiController?.Init(gameController);

		LightsOff(muted: true);

		foreach (var gambler in gamblerScripts)
		{
			if (!dto.allGamblers.Any(gamblerDto => gambler.Name == gamblerDto.name)) Destroy(gambler.GameObject);
		}
		gamblerScripts.RemoveAll(gambler => !dto.allGamblers.Any(gamblerDto => gambler.Name == gamblerDto.name));

		List<IGamblerController> igamblers = new();
		foreach (var gambler in gamblerScripts)
		{
			GamblerStateDto gamblerStateDto = dto.allGamblers.Find(gamblerDto => gamblerDto.name == gambler.name);

			gambler.Init(gameController, audioController, gamblerStateDto);

			if (dto.activeGamblers.Any(gamblerDto => gamblerDto == gambler.name))
				igamblers.Add(gambler);
		}

		AssignHandlers();

		tableController.PlayStateImmediate("Base Layer.StayUp");
		StartCoroutine(LightsOnAndWait());

		gameController.InitiateGame(igamblers, dto: dto);
	}

	private void AssignHandlers()
	{
		gameController.OnTrumpAssigned += HandleTrumpAssigned;
		gameController.OnTurnChanged += HandleTurnChanged;
		gameController.OnCardsMovedToTable += HandleCardsMovedToTable;
		gameController.OnCardsBeaten += HandleCardsBeaten;
		gameController.OnCardsTaken += HandleCardsTaken;
		gameController.OnDeckCountChanged += HandleDeckCountChanged;
		gameController.OnPlayersCountChanged += HandlePlayersCountChanged;
		gameController.OnGameOver += HandleGameOver;
		gameController.OnPlayerLeave += HandlePlayerLeave;
	}

	private void OnEnable()
	{
		textBoxController.OnEmptyQueue += () => animationOrchestrator.HaltAnimations(false);

		debugUIController.OnNewGameRequested += HandleNewGameRequested;
		debugUIController.OnGameOverRequested += ShowGameOver;
		debugUIController.OnRestartRequested += HandleRestartRequested;

		pauseUIController.OnExitToMainMenuRequested += HandleExitToMainMenu;
	}

	private void OnDestroy()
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

		debugUIController.OnNewGameRequested -= HandleNewGameRequested;
		debugUIController.OnGameOverRequested -= ShowGameOver;
		debugUIController.OnRestartRequested -= HandleRestartRequested;

		pauseUIController.OnExitToMainMenuRequested -= HandleExitToMainMenu;
	}

	private void HandleNewGameRequested()
	{
		animationOrchestrator.StopAllAnimations();
		InitializeGame();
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
		audioController.PlayLightOn();
	}

	private void HandleGameOver(string name)
	{
		debugUIController?.UpdateLeft(0);

		Debug.Log($"Game Over! Fool: {name}");

		audioController.PlayLightOn();

		BurnSpawnedCards(duration: 5f);

		int foolIndex = gamblerScripts.FindIndex(g => g.Name == name);
		IGamblerController fool = gamblerScripts[foolIndex];

		fool.SetLightColor(Color.red, 20);
		fool.PlayGameOverAndWait();

		if (name != "Player")
		{
			animationOrchestrator.Enqueue(() => textBoxController.EnqueueText(gameOverLines[gamblerScripts.Count - 2]));
			animationOrchestrator.Enqueue(() => animationOrchestrator.HaltAnimations(true));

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
		foreach (var card in cards)
		{
			GameObject cardObj = gambler.SpawnedCards[card];
			gambler.SpawnedCards.Remove(card);
			spawnedCards.Add(card, cardObj);

			Debug.Log($"Moving {cardObj.name} to table");

			actionQueue.Add(() => MoveCardAndWait(
				cardObj.GetComponent<CardMovement>(),
				targetRotation: gambler.GameObject.transform.rotation.RandomEulerOffset(0, 0, -10f, 10f, 0, 0),
				targetPosition: randomPoint.RandomOffset(-0.05f, 0.05f, 0.00001f * idx, 0.0001f * idx, -0.05f, 0.05f)
				));

			idx++;
		}

		actionQueue.Add(gambler.PlayMoveCardsAndWait);

		animationOrchestrator.EnqueueParallel(actionQueue);
	}

	private void HandleCardsBeaten(List<Card> cards)
	{
		debugUIController.ClearAttack();

		BurnSpawnedCards(duration: 1f);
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
			foreach (var kpv in spawnedCards) Destroy(kpv.Value);
			spawnedCards.Clear();
		});

		StartCoroutine(gambler.PlayTakeCardsAndWait());
	}

	private void HandleRestartRequested()
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	private void HandleExitToMainMenu()
	{
		GameStateDto stateDto = BuildGameStateDto();
		SaveLoadController.SaveData(stateDto);

		SceneManager.LoadScene("MenuScene");
	}

	private GameStateDto BuildGameStateDto()
	{
		List<string> activeGamblers = new();
		foreach (var gambler in gameController.gamblers)
		{
			activeGamblers.Add(gambler.Name);
		}

		return new()
		{
			tableCards = gameController.tableCards,
			deck = gameController.deck,
			activeGamblers = activeGamblers,
			allGamblers = BuildGamblerStateDtos(gamblerScripts),
			playerTurn = gameController.PlayerTurn,
			isAttacking = gameController.IsAttacking,
			isTransfer = gameController.IsTransfer,
			trumpCard = gameController.TrumpCard,
			foolPlayerIndex = gameController.FoolPlayerIndex,
		};
	}

	private List<GamblerStateDto> BuildGamblerStateDtos<T>(List<T> gamblers) where T : IGamblerController
	{
		List<GamblerStateDto> gamblerStateDtos = new();

		foreach (var gambler in gamblers)
		{
			gamblerStateDtos.Add(new()
			{
				isAllowed = gambler.IsAllowed,
				isBot = gambler.IsBot,
				name = gambler.Name,
				cards = gambler.Cards.ToList(),
				selectedCards = gambler.SelectedCards
			});
		}

		return gamblerStateDtos;
	}

	private IEnumerator MoveCardAndWait(CardMovement card, Vector3? targetPosition = null, Quaternion? targetRotation = null)
	{
		audioController.PlayCardMove();

		card.MoveWorld(position: targetPosition, rotation: targetRotation);

		yield return new WaitUntil(() => !card.IsMoving);
	}

	private IEnumerator BurnCardAndWait(GameObject card, float duration = 1)
	{
		CardAppearance cardAppearance = null;

		if (card != null)
		{
			cardAppearance = card.GetComponent<CardAppearance>();
		}

		if (cardAppearance != null)
		{
			cardAppearance.Burn(duration);
			yield return new WaitUntil(() => !cardAppearance.IsBurning);
		}
	}

	private void BurnSpawnedCards(float duration = 1)
	{
		List<Func<IEnumerator>> actionQueue = new();
		foreach (var kpv in spawnedCards)
		{
			actionQueue.Add(() => BurnCardAndWait(kpv.Value, duration));
		}
		animationOrchestrator.EnqueueParallel(actionQueue);

		animationOrchestrator.Enqueue(() =>
		{
			if (spawnedCards.Count != 0)
			{
				foreach (var kpv in spawnedCards) Destroy(kpv.Value);
				spawnedCards.Clear();
			}
		});
	}

	private void LightsOff(bool muted)
	{
		mainLight.enabled = false;

		audioController.StopAllAudio();

		if (!muted) audioController.PlayMultipleLightsOn();

		foreach (IGamblerController gambler in gamblerScripts) gambler.LightOff();
	}

	private IEnumerator LightsOnAndWait()
	{
		mainLight.enabled = true;

		audioController.PlayLightOn();

		audioController.SetLightHumVolume(0.1f);
		audioController.StartLightHum();

		yield return _waitForSeconds1;

		foreach (IGamblerController gambler in gamblerScripts) gambler.LightOn();
		audioController.PlayMultipleLightsOn();

		audioController.SetLightHumVolume(0.25f);

		yield return _waitForSeconds1;
	}

	private IEnumerator StartNewGame(IGamblerController fool, int foolIndex)
	{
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
		audioController.PlayLightOn();

		ShowGameEnd();
	}

	private void ShowGameOver()
	{
		Debug.Log("Game over! You are the fool");

		AudioClip riser = Resources.Load<AudioClip>("Sfx/Riser");
		AudioClip riserTail = Resources.Load<AudioClip>("Sfx/RiserTail");

		audioController.StopAmbientAudio();
		audioController.Play("Sfx/Heartbeat");

		animationOrchestrator.Enqueue(() => StartCoroutine(audioController.PlayAsync(riser)));

		animationOrchestrator.EnqueueParallel(new()
		{
			() => uiController.FadeInTint(duration: 5f, targetOpacity: 0.5f),
			() => uiController.FadeInAberration(duration: 5f, targetIntensity: 1f),
			() => uiController.FadeInVignette(duration: 5f, targetIntensity: 0.65f),
			() => uiController.FadeInZoom(duration: 5f, targetFov: 75f)
		});

		animationOrchestrator.Enqueue(() => uiController.ShowBlackScreen(true));
		animationOrchestrator.Enqueue(() => animationOrchestrator.Wait(1f));

		animationOrchestrator.Enqueue(() => textBoxController.EnqueueText(new Tuple<string, float, bool>("...", .10f, true)));
		animationOrchestrator.Enqueue(() => animationOrchestrator.HaltAnimations(true));

		animationOrchestrator.Enqueue(() => SceneManager.LoadScene("GameOver"));
	}

	private void ShowGameEnd()
	{
		Debug.Log("Game over! No oppenents left");
		animationOrchestrator.HaltAnimations(true);

		textBoxController.EnqueueText(
			"You won! How exciting!",
			"Sadly you won't be able to get the proper end.",
			"Since this is only a demo of the game.",
			"Now, would you like to try again?"
		);

		animationOrchestrator.Enqueue(() => SceneManager.LoadScene("MenuScene"));
	}
}
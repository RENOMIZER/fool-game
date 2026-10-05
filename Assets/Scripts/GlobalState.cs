using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.UIElements;

public class GlobalState : MonoBehaviour
{
	public static GlobalState Instance { get; private set; }

	public DebugUIController DebugUIController { get; private set; }


	int _playerTurn;
	public int PlayerTurn
	{
		get => _playerTurn;
		set
		{
			_playerTurn = value;
			DebugUIController.UpdateTurn(gamblers[PlayerTurn].name);
		}
	}

	[NonSerialized]
	public RangeObservableCollection<Card> attackCards = new();
	[NonSerialized]
	public RangeObservableCollection<Card> defendCards = new();
	[NonSerialized]
	public RangeObservableCollection<Card> deck = new();
	[SerializeField]
	public PanelRenderer debugPanelRenderer;
	public Card trumpCard;
	public List<GamblerScript> gamblerScripts;
	public bool firstTurn = true;
	public int foolPlayer = -1;
	public bool isGameReady;
	public bool chooseCards = false;

	[SerializeField]
	FontDefinition debugFont;
	readonly List<GameObject> gamblers = new();

	void OnEnable()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(this);
			return;
		}

		DebugUIController = new DebugUIController(debugPanelRenderer, debugFont);

		Instance = this;
	}

	void OnDisable()
	{
		deck.CollectionChanged -= OnDeckChanged;
		attackCards.CollectionChanged -= OnAttackChanged;
		defendCards.CollectionChanged -= OnDefendChanged;
	}

	void Start() { InitiateGame(); }

	public void InitiateGame()
	{
		isGameReady = false;
		firstTurn = true;

		deck = DeckUtility.CreateDeck();
		deck.Shuffle();

		attackCards.Clear();
		defendCards.Clear();

		deck.CollectionChanged += OnDeckChanged;
		attackCards.CollectionChanged += OnAttackChanged;
		defendCards.CollectionChanged += OnDefendChanged;

		GameObject.FindGameObjectsWithTag("Gambler", gamblers);

		gamblers.Sort((p1, p2) => Comparer<string>.Default.Compare(p1.name, p2.name));

		int idx = 0;
		foreach (GameObject gamblerObj in gamblers)
		{
			GamblerScript gamblerScript = gamblerObj.GetComponent<GamblerScript>();
			gamblerScripts.Add(gamblerScript);
			gamblerScript.cards.Clear();

			gamblerScript.initialTurn = idx;

			idx++;
		}

		for (int dealtCards = 6 * gamblers.Count; dealtCards > 0; dealtCards--)
		{
			gamblerScripts[dealtCards % gamblers.Count].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		trumpCard = deck[0];
		DebugUIController.UpdateTrump($"{deck[0].Price} of {deck[0].Suit}s");
		deck.RemoveAt(0);

		PlayerTurn = foolPlayer == -1 ? UnityEngine.Random.Range(0, gamblers.Count) : (foolPlayer + 1) % gamblers.Count;
		isGameReady = true;
	}

	public void PlayFirstCard(List<Card> cards)
	{
		foreach (Card card in cards)
		{
			attackCards.Add(card);
		}

		firstTurn = false;

		PlayerTurn = (PlayerTurn + 1) % gamblers.Count;
	}

	public void PlayDefendCard(Card card)
	{
		defendCards.Add(card);
	}

	public void PlayAttackCard(List<Card> cards)
	{
		foreach (Card card in cards)
		{
			attackCards.Add(card);
		}

		PlayerTurn = (PlayerTurn + 1) % gamblers.Count;
	}

	public List<Card> TakeCards()
	{
		List<Card> cards = new();

		cards.AddRange(attackCards);
		cards.AddRange(defendCards);

		attackCards.Clear();
		defendCards.Clear();

		PlayerTurn = (PlayerTurn + 1) % gamblers.Count;

		ServeCards();

		return cards;
	}

	public void BeatCards()
	{
		attackCards.Clear();
		defendCards.Clear();

		PlayerTurn = (PlayerTurn + 1) % gamblers.Count;

		ServeCards();
	}

	public void ServeCards()
	{
		while (gamblerScripts[PlayerTurn].cards.Count < 6 && deck.Count > 0)
		{
			Debug.Log($"{gamblers[PlayerTurn].name} refill {deck[0].Price} of {deck[0].Suit}s");
			gamblerScripts[PlayerTurn].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		for (int i = 0; i < gamblers.Count - 2; i++)
		{
			GamblerScript gambler = gamblerScripts[(PlayerTurn + 2 + i) % gamblers.Count];

			while (gambler.cards.Count < 6 && deck.Count > 0)
			{
				Debug.Log($"{gamblers[(PlayerTurn + 2 + i) % gamblers.Count].name} refill {deck[0].Price} of {deck[0].Suit}s");
				gambler.cards.Add(deck[0]);
				deck.RemoveAt(0);
			}
		}

		while (gamblerScripts[(PlayerTurn + 1) % gamblers.Count].cards.Count < 6 && deck.Count > 0)
		{
			Debug.Log($"{gamblers[(PlayerTurn + 1) % gamblers.Count].name} refill {deck[0].Price} of {deck[0].Suit}s");
			gamblerScripts[(PlayerTurn + 1) % gamblers.Count].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}
	}

	public void LeaveGame(int playerId)
	{
		gamblers.RemoveAt(playerId);
		gamblerScripts.RemoveAt(playerId);

		PlayerTurn %= gamblers.Count;
	}

	public void EndGame()
	{
		foolPlayer = gamblerScripts[0].initialTurn;

		gamblers.Clear();
		gamblerScripts.Clear();
	}

	void OnDeckChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (sender is RangeObservableCollection<Card> deck)
		{
			DebugUIController.UpdateDeck(deck);
		}
	}

	void OnAttackChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (sender is RangeObservableCollection<Card> attack)
		{
			DebugUIController.UpdateAttack(attack);
		}
	}

	void OnDefendChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (sender is RangeObservableCollection<Card> defend)
		{
			DebugUIController.UpdateDefend(defend);
		}
	}
}
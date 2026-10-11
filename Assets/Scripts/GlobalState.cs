using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class GlobalState : MonoBehaviour
{
	public static GlobalState Instance { get; private set; }

	public DebugUIController DebugUIController { get; private set; }
	public UIController UIController { get; private set; }

	[SerializeField] private int _playerTurn;
	public int PlayerTurn
	{
		get => _playerTurn;
		set
		{
			_playerTurn = value;
			DebugUIController.UpdateTurn(gamblerScripts[_playerTurn].gameObject.name, _playerTurn);
		}
	}

	[NonSerialized] public readonly RangeObservableCollection<Card> attackCards = new();
	[NonSerialized] public readonly List<Card> defendCards = new();
	[NonSerialized] RangeObservableCollection<Card> deck = new();

	public bool isChooseCards = false;
	public bool isGameReady = false;
	public bool isAttacking = false;
	public bool isTransfer = false;
	public bool isAnimating = false;

	[NonSerialized] public int? foolPlayer = null;
	[NonSerialized] public int? humanPlayer = null;

	public Card trumpCard;

	public List<GamblerScript> gamblerScripts = new();

	public FontDefinition debugFont;
	public PanelRenderer debugPanelRenderer;
	public PanelRenderer uiPanelRenderer;

	void OnEnable()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(this);
			return;
		}

		DebugUIController = new DebugUIController(debugPanelRenderer, debugFont);
		UIController = new UIController(uiPanelRenderer);

		Instance = this;
	}

	void OnDisable()
	{
		deck.CollectionChanged -= OnDeckChanged;
		attackCards.CollectionChanged -= OnAttackChanged;
	}

	void Start() { InitiateGame(); }

	public void InitiateGame()
	{
		isChooseCards = false;
		isGameReady = false;
		isAttacking = false;
		isTransfer = false;
		isAnimating = false;

		deck = DeckUtility.CreateDeck();

		gamblerScripts.Clear();
		attackCards.Clear();
		defendCards.Clear();

		deck.CollectionChanged += OnDeckChanged;
		attackCards.CollectionChanged += OnAttackChanged;

		List<GameObject> gamblers = new();
		GameObject.FindGameObjectsWithTag("Gambler", gamblers);

		gamblers.Sort((p1, p2) => Comparer<string>.Default.Compare(p1.name, p2.name));

		int idx = 0;
		foreach (GameObject gamblerObj in gamblers)
		{
			GamblerScript gamblerScript = gamblerObj.GetComponent<GamblerScript>();
			gamblerScripts.Add(gamblerScript);

			gamblerScript.enabled = true;
			gamblerScript.initialTurn = idx;

			gamblerScript.cards.Clear();

			idx++;
		}

		for (int dealtCards = 6 * gamblers.Count; dealtCards > 0; dealtCards--)
		{
			gamblerScripts[dealtCards % gamblers.Count].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		trumpCard = deck[0];
		DebugUIController.UpdateTrump($"{deck[0].Price} of {deck[0].Suit}s");
		DebugUIController.UpdateLeft(gamblerScripts.Count);
		deck.RemoveAt(0);

		PlayerTurn = ((foolPlayer + 1) % gamblers.Count) ?? UnityEngine.Random.Range(0, gamblers.Count);
		isGameReady = true;
	}

	public Fail PlayCards(List<Card> cards)
	{
		if (isAttacking)
		{
			Debug.Log($"{gamblerScripts[PlayerTurn].name} is defending");

			bool isTransfering = false;

			if (cards.Count > attackCards.Count) return Fail.TooMuch;
			if (cards.Count < attackCards.Count && cards.Count > 1) return Fail.NotEnough;
			if (cards.Count == 1) isTransfering = true;

			if (isTransfering)
			{
				Fail fail = PlayTransfer(cards);
				if (fail != Fail.Skip) return fail;
			}

			List<Card> remainingCards = new(cards);
			foreach (Card attackCard in attackCards)
			{
				Card defendCard = remainingCards
					.Where(c => c.Suit == attackCard.Suit && (c.Price > attackCard.Price || c.Price == CardPrice.Ace && attackCard.Price == CardPrice.King))
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (defendCard.Equals(default(Card)) && attackCard.Suit != trumpCard.Suit)
				{
					defendCard = remainingCards
						.Where(c => c.Suit == trumpCard.Suit)
						.OrderBy(c => c.Price)
						.FirstOrDefault();
				}

				if (defendCard.Equals(default(Card))) return Fail.Illegal;

				remainingCards.Remove(defendCard);
			}

			attackCards.Clear();

			Debug.Log($"Removing cards from {gamblerScripts[PlayerTurn].name}");

			gamblerScripts[PlayerTurn].cards.RemoveRange(cards);

			Debug.Log($"{gamblerScripts[PlayerTurn].name} has {gamblerScripts[PlayerTurn].cards.Count} cards left");

			ServeCards();

			isAttacking = false;

			int temp = (PlayerTurn + (isTransfer ? 0 : 1)) % gamblerScripts.Count;
			isTransfer = false;

			PlayerTurn = temp;

			return Fail.None;
		}

		if (!cards.All(card => card.Price == cards[0].Price)) return Fail.Mismatch;

		Debug.Log($"{gamblerScripts[PlayerTurn].name} is attacking");

		attackCards.AddRange(cards);

		Debug.Log($"Removing cards from {gamblerScripts[PlayerTurn].name}");

		gamblerScripts[PlayerTurn].cards.RemoveRange(cards);

		Debug.Log($"{gamblerScripts[PlayerTurn].name} has {gamblerScripts[PlayerTurn].cards.Count} cards left");

		isAttacking = true;
		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;

		return Fail.None;
	}

	Fail PlayTransfer(List<Card> cards)
	{
		if (cards[0].Price != attackCards[0].Price)
		{
			if (attackCards.Count > 1) return Fail.Illegal;
			return Fail.Skip;
		}

		Debug.Log($"{gamblerScripts[PlayerTurn].name} is transfering");

		attackCards.AddRange(cards);
		gamblerScripts[PlayerTurn].cards.RemoveRange(cards);

		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;

		return Fail.None;
	}

	public void TakeCards()
	{
		Debug.Log($"{gamblerScripts[PlayerTurn].name} takes the cards");

		gamblerScripts[PlayerTurn].cards.AddRange(attackCards);
		attackCards.Clear();

		Debug.Log($"{gamblerScripts[PlayerTurn].name} has {gamblerScripts[PlayerTurn].cards.Count} cards left");

		ServeCards();

		isAttacking = false;
		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;
	}

	public void ServeCards()
	{
		while (gamblerScripts[PlayerTurn].cards.Count < 6 && deck.Count > 0)
		{
			Debug.Log($"{gamblerScripts[PlayerTurn].name} refill {deck[0].Price} of {deck[0].Suit}s");
			gamblerScripts[PlayerTurn].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		for (int i = 0; i < gamblerScripts.Count - 2; i++)
		{
			GamblerScript gambler = gamblerScripts[(PlayerTurn + 2 + i) % gamblerScripts.Count];

			while (gambler.cards.Count < 6 && deck.Count > 0)
			{
				Debug.Log($"{gambler.name} refill {deck[0].Price} of {deck[0].Suit}s");
				gambler.cards.Add(deck[0]);
				deck.RemoveAt(0);
			}
		}

		while (gamblerScripts[(PlayerTurn + 1) % gamblerScripts.Count].cards.Count < 6 && deck.Count > 0)
		{
			Debug.Log($"{gamblerScripts[(PlayerTurn + 1) % gamblerScripts.Count].name} refill {deck[0].Price} of {deck[0].Suit}s");
			gamblerScripts[(PlayerTurn + 1) % gamblerScripts.Count].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}
	}

	public void LeaveGame(int playerId)
	{
		gamblerScripts.RemoveAt(playerId);

		DebugUIController.UpdateLeft(gamblerScripts.Count);

		PlayerTurn %= gamblerScripts.Count;
	}

	public void EndGame()
	{
		foolPlayer = gamblerScripts[0].initialTurn;

		DebugUIController.UpdateLeft(0);

		gamblerScripts.Clear();
	}

	void OnDeckChanged(object sender, NotifyCollectionChangedEventArgs e) { DebugUIController.UpdateDeck((RangeObservableCollection<Card>)sender); }

	void OnAttackChanged(object sender, NotifyCollectionChangedEventArgs e) { DebugUIController.UpdateAttack((RangeObservableCollection<Card>)sender); }
}
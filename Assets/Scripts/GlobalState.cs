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

	[SerializeField] private int _playerTurn;
	public int PlayerTurn
	{
		get => _playerTurn;
		set
		{
			_playerTurn = value;
			DebugUIController.UpdateTurn(gamblerScripts[_playerTurn].gameObject.name);
		}
	}

	[NonSerialized] public readonly RangeObservableCollection<Card> attackCards = new();
	[NonSerialized] public readonly RangeObservableCollection<Card> defendCards = new();
	[NonSerialized] RangeObservableCollection<Card> deck = new();

	public bool isChooseCards = false;
	public bool isGameReady = false;
	public bool isAttacking = false;

	[NonSerialized] public int? foolPlayer = null;

	public Card trumpCard;

	public List<GamblerScript> gamblerScripts = new();

	public FontDefinition debugFont;
	public PanelRenderer debugPanelRenderer;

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
		isAttacking = false;

		deck = DeckUtility.CreateDeck();

		gamblerScripts.Clear();
		attackCards.Clear();
		defendCards.Clear();

		deck.CollectionChanged += OnDeckChanged;
		attackCards.CollectionChanged += OnAttackChanged;
		defendCards.CollectionChanged += OnDefendChanged;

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

			Debug.Log($"{gamblerScript.cards.Count}, {gamblerScript.spawnedCards.Count}");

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

		PlayerTurn = ((foolPlayer + 1) % gamblers.Count) ?? UnityEngine.Random.Range(0, gamblers.Count);
		isGameReady = true;
	}

	public Fail PlayCards(List<Card> cards)
	{
		if (isAttacking)
		{
			if (cards.Count < attackCards.Count) return Fail.NotEnough;
			if (cards.Count > attackCards.Count) return Fail.TooMuch;

			foreach (Card attackCard in attackCards)
			{
				Card defendCard = cards
					.Where(c => c.Suit == attackCard.Suit && c.Price > attackCard.Price)
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (defendCard.Equals(default(Card)) && attackCard.Suit != trumpCard.Suit)
				{
					defendCard = cards
						.Where(c => c.Suit == trumpCard.Suit)
						.OrderBy(c => c.Price)
						.FirstOrDefault();
				}

				if (defendCard.Equals(default(Card))) return Fail.Illegal;

				cards.Remove(defendCard);
			}

			attackCards.Clear();
			gamblerScripts[PlayerTurn].cards.RemoveRange(cards);

			ServeCards();

			isAttacking = false;
			PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;

			return Fail.None;
		}

		attackCards.AddRange(cards);
		gamblerScripts[PlayerTurn].cards.RemoveRange(cards);

		ServeCards();

		isAttacking = true;
		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;

		return Fail.None;
	}

	public void TakeCards()
	{
		gamblerScripts[PlayerTurn].cards.AddRange(attackCards);
		attackCards.Clear();

		ServeCards();

		isAttacking = false;
		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;
	}

	public void ServeCards()
	{
		while (gamblerScripts[PlayerTurn].cards.Count < 6 && deck.Count > 0)
		{
			Debug.Log($"{gamblerScripts[PlayerTurn].gameObject.name} refill {deck[0].Price} of {deck[0].Suit}s");
			gamblerScripts[PlayerTurn].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		for (int i = 0; i < gamblerScripts.Count - 2; i++)
		{
			GamblerScript gambler = gamblerScripts[(PlayerTurn + 2 + i) % gamblerScripts.Count];

			while (gambler.cards.Count < 6 && deck.Count > 0)
			{
				gambler.cards.Add(deck[0]);
				deck.RemoveAt(0);
			}
		}

		while (gamblerScripts[(PlayerTurn + 1) % gamblerScripts.Count].cards.Count < 6 && deck.Count > 0)
		{
			gamblerScripts[(PlayerTurn + 1) % gamblerScripts.Count].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}
	}

	public void LeaveGame(int playerId)
	{
		gamblerScripts.RemoveAt(playerId);

		PlayerTurn %= gamblerScripts.Count;
	}

	public void EndGame()
	{
		foolPlayer = gamblerScripts[0].initialTurn;

		gamblerScripts.Clear();
	}

	void OnDeckChanged(object sender, NotifyCollectionChangedEventArgs e) { DebugUIController.UpdateDeck((RangeObservableCollection<Card>)sender); }

	void OnAttackChanged(object sender, NotifyCollectionChangedEventArgs e) { DebugUIController.UpdateAttack((RangeObservableCollection<Card>)sender); }

	void OnDefendChanged(object sender, NotifyCollectionChangedEventArgs e) { DebugUIController.UpdateDefend((RangeObservableCollection<Card>)sender); }
}
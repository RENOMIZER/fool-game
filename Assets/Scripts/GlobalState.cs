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
			DebugUIController.UpdateTurn(gamblerScripts[_playerTurn].gameObject.name);
		}
	}

	[NonSerialized] public readonly RangeObservableCollection<Card> attackCards = new();
	[NonSerialized] public readonly RangeObservableCollection<Card> defendCards = new();
	[NonSerialized] RangeObservableCollection<Card> deck = new();

	public bool isFirstTurn = true;
	public bool isChooseCards = false;
	public bool isGameReady = false;
	public bool isAttacking = false;

	[NonSerialized] public int? foolPlayer = null;

	public Card trumpCard;

	public List<GamblerScript> gamblerScripts = new();

	[SerializeField] FontDefinition debugFont;
	[SerializeField] PanelRenderer debugPanelRenderer;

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
		isFirstTurn = true;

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

		PlayerTurn = ((foolPlayer + 1) % gamblers.Count) ?? UnityEngine.Random.Range(0, gamblers.Count);
		isGameReady = true;
	}

	// public void PlayCards(List<Card> cards)
	// {
	// 	if (isAttacking)
	// 	{
	// 		return;
	// 	}

	// 	attackCards.AddRange(cards);
	// 	gamblerScripts[PlayerTurn].cards.RemoveRange(cards);

	// 	isAttacking = true;
	// 	PlayerTurn++;

	// 	return;
	// }

	public void PlayFirstCard(List<Card> cards)
	{
		foreach (Card card in cards)
		{
			attackCards.Add(card);
		}

		isFirstTurn = false;

		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;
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

		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;
	}

	public List<Card> TakeCards()
	{
		List<Card> cards = new();

		cards.AddRange(attackCards);
		cards.AddRange(defendCards);

		attackCards.Clear();
		defendCards.Clear();

		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;

		ServeCards();

		return cards;
	}

	public void BeatCards()
	{
		attackCards.Clear();
		defendCards.Clear();

		PlayerTurn = (PlayerTurn + 1) % gamblerScripts.Count;

		ServeCards();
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
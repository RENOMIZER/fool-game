using System;
using System.Collections.Generic;
using System.Linq;

public class GameController
{
	public readonly List<Card> tableCards = new();
	public List<Card> deck = new();

	public List<IGambler> gamblers = new();

	public int PlayerTurn { get; private set; }
	public bool IsAttacking { get; private set; }
	public bool IsTransfer { get; private set; }
	public Card TrumpCard { get; private set; }
	public int FoolPlayerIndex { get; private set; } = -1;

	public event Action<Card> OnTrumpAssigned;
	public event Action<string, int> OnTurnChanged;
	public event Action<List<Card>> OnCardsMovedToTable;
	public event Action<List<Card>> OnCardsTaken;
	public event Action<List<Card>> OnCardsBeaten;
	public event Action<List<Card>> OnDeckCountChanged;
	public event Action<int> OnPlayersCountChanged;
	public event Action<int, string> OnGameOver;

	private readonly Random _random = new();

	public void InitiateGame(List<IGambler> initialGamblers, int previousFoolIndex = -1)
	{
		IsAttacking = false;
		IsTransfer = false;

		deck = DeckUtility.CreateDeck();
		gamblers.Clear();
		gamblers.AddRange(initialGamblers);
		tableCards.Clear();

		gamblers.Sort((p1, p2) => string.Compare(p1.Name, p2.Name));

		foreach (var gambler in gamblers)
		{
			gambler.ClearHand();
			gambler.IsAllowed = false;
		}

		for (int dealtCards = 6 * gamblers.Count; dealtCards > 0; dealtCards--)
		{
			int playerIndex = dealtCards % gamblers.Count;
			gamblers[playerIndex].Cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		TrumpCard = deck[0];
		deck.RemoveAt(0);
		OnTrumpAssigned?.Invoke(TrumpCard);

		PlayerTurn = previousFoolIndex >= 0
			? ((previousFoolIndex + 1) % gamblers.Count)
			: _random.Next(0, gamblers.Count);

		OnTurnChanged?.Invoke(gamblers[PlayerTurn].Name, PlayerTurn);
		OnDeckCountChanged?.Invoke(deck);
		OnPlayersCountChanged?.Invoke(gamblers.Count);
	}

	public Fail PlayCards(List<Card> cards)
	{
		if (IsAttacking) return PlayDefend(cards);
		return PlayAttack(cards);
	}

	private Fail PlayAttack(List<Card> cards)
	{
		if (!cards.All(card => card.Price == cards[0].Price)) return Fail.Mismatch;

		var currentPlayer = gamblers[PlayerTurn];

		foreach (var card in cards)
		{
			currentPlayer.Cards.Remove(card);
		}
		tableCards.AddRange(cards);

		UnityEngine.Debug.Log($"Added {cards.Count} cards to the table");

		OnCardsMovedToTable?.Invoke(cards);

		IsAttacking = true;
		currentPlayer.IsAllowed = false;
		PlayerTurn = (PlayerTurn + 1) % gamblers.Count;

		OnTurnChanged?.Invoke(gamblers[PlayerTurn].Name, PlayerTurn);
		return Fail.None;
	}

	private Fail PlayDefend(List<Card> cards)
	{
		if (cards.Count > tableCards.Count) return Fail.TooMuch;
		if (cards.Count < tableCards.Count && cards.Count > 1) return Fail.NotEnough;

		if (cards.Count == 1)
		{
			Fail fail = TransferCards(cards[0]);
			if (fail != Fail.Skip) return fail;
		}

		List<Card> remainingCards = new(cards);
		foreach (Card attackCard in tableCards)
		{
			Card defendCard = remainingCards
				.Where(c => c.Suit == attackCard.Suit && (c.Price > attackCard.Price || c.Price == CardPrice.Ace && attackCard.Price == CardPrice.King))
				.OrderBy(c => c.Price)
				.FirstOrDefault();

			if (defendCard.Equals(default(Card)) && attackCard.Suit != TrumpCard.Suit)
			{
				defendCard = remainingCards
					.Where(c => c.Suit == TrumpCard.Suit)
					.OrderBy(c => c.Price)
					.FirstOrDefault();
			}

			if (defendCard.Equals(default(Card))) return Fail.Illegal;

			remainingCards.Remove(defendCard);
		}

		UnityEngine.Debug.Log($"Beat {tableCards.Count} cards");

		var currentPlayer = gamblers[PlayerTurn];
		foreach (var card in cards)
		{
			currentPlayer.Cards.Remove(card);
		}
		tableCards.Clear();

		OnCardsMovedToTable?.Invoke(cards);
		OnCardsBeaten?.Invoke(cards);

		ServeCards();

		IsAttacking = false;
		int temp = (PlayerTurn + (IsTransfer ? 0 : 1)) % gamblers.Count;
		IsTransfer = false;

		currentPlayer.IsAllowed = false;
		PlayerTurn = temp;

		OnTurnChanged?.Invoke(gamblers[PlayerTurn].Name, PlayerTurn);
		return Fail.None;
	}

	private Fail TransferCards(Card card)
	{
		if (card.Price != tableCards[0].Price)
		{
			if (tableCards.Count > 1) return Fail.Illegal;
			return Fail.Skip;
		}

		var currentPlayer = gamblers[PlayerTurn];
		currentPlayer.Cards.Remove(card);
		tableCards.Add(card);

		OnCardsMovedToTable?.Invoke(new List<Card> { card });

		currentPlayer.IsAllowed = false;
		PlayerTurn = (PlayerTurn + 1) % gamblers.Count;

		OnTurnChanged?.Invoke(gamblers[PlayerTurn].Name, PlayerTurn);
		return Fail.None;
	}

	public void TakeCards()
	{
		var currentPlayer = gamblers[PlayerTurn];

		foreach (var card in tableCards)
		{
			currentPlayer.Cards.Add(card);
		}

		UnityEngine.Debug.Log($"Took {tableCards.Count} cards from the table");

		OnCardsTaken?.Invoke(tableCards);
		tableCards.Clear();

		ServeCards();

		IsAttacking = false;
		currentPlayer.IsAllowed = false;
		PlayerTurn = (PlayerTurn + 1) % gamblers.Count;

		OnTurnChanged?.Invoke(gamblers[PlayerTurn].Name, PlayerTurn);
	}

	public void ServeCards()
	{
		while (gamblers[PlayerTurn].Cards.Count < 6 && deck.Count > 0)
		{
			gamblers[PlayerTurn].Cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		for (int i = 0; i < gamblers.Count - 2; i++)
		{
			var gambler = gamblers[(PlayerTurn + 2 + i) % gamblers.Count];

			while (gambler.Cards.Count < 6 && deck.Count > 0)
			{
				gambler.Cards.Add(deck[0]);
				deck.RemoveAt(0);
			}
		}

		int defenderIndex = (PlayerTurn + 1) % gamblers.Count;
		while (gamblers[defenderIndex % gamblers.Count].Cards.Count < 6 && deck.Count > 0)
		{
			gamblers[defenderIndex % gamblers.Count].Cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		OnDeckCountChanged?.Invoke(deck);
	}

	public void LeaveGame(IGambler player)
	{
		player.IsAllowed = false;

		gamblers.Remove(player);

		PlayerTurn %= gamblers.Count;
		OnTurnChanged?.Invoke(gamblers[PlayerTurn].Name, PlayerTurn);

		if (gamblers.Count == 1)
		{
			FoolPlayerIndex = gamblers[0].GetHashCode();
			gamblers[0].IsAllowed = false;

			OnGameOver?.Invoke(FoolPlayerIndex, gamblers[0].Name);

			gamblers.Clear();
			return;
		}

		OnPlayersCountChanged?.Invoke(gamblers.Count);
	}
}
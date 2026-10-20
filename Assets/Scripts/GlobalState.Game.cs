using System.Collections.Generic;
using System.Linq;
using UnityEngine;

partial class GlobalState
{
	public void InitiateGame()
	{
		isChooseCards = isGameReady = isAttacking = isTransfer = false;

		deck = DeckUtility.CreateDeck();

		gamblerScripts.Clear();
		tableCards.Clear();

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

		playerTurn = ((foolPlayer + 1) % gamblers.Count) ?? Random.Range(0, gamblers.Count);

		DebugUIController.UpdateTurn(gamblerScripts[playerTurn].name, playerTurn);
		DebugUIController.UpdateDeck(deck);

		isGameReady = true;
	}

	public Fail PlayCards(List<Card> cards)
	{
		if (isAttacking) return PlayDefend(cards);

		return PlayAttack(cards);
	}

	private Fail PlayAttack(List<Card> cards)
	{
		List<Card> tempCards = new(cards);
		if (!tempCards.All(card => card.Price == tempCards[0].Price)) return Fail.Mismatch;

		Debug.Log($"{gamblerScripts[playerTurn].name} is attacking");

		tableCards.AddRange(cards);

		Debug.Log($"Removing cards from {gamblerScripts[playerTurn].name}");

		gamblerScripts[playerTurn].cards.RemoveRange(cards);

		Debug.Log($"{gamblerScripts[playerTurn].name} has {gamblerScripts[playerTurn].cards.Count} cards left");

		isAttacking = true;
		playerTurn = (playerTurn + 1) % gamblerScripts.Count;
		DebugUIController.UpdateTurn(gamblerScripts[playerTurn].name, playerTurn);

		DebugUIController.UpdateAttack(tableCards);

		return Fail.None;
	}

	private Fail PlayDefend(List<Card> cards)
	{
		Debug.Log($"{gamblerScripts[playerTurn].name} is defending");

		bool isTransfering = false;

		if (cards.Count > tableCards.Count) return Fail.TooMuch;
		if (cards.Count < tableCards.Count && cards.Count > 1) return Fail.NotEnough;
		if (cards.Count == 1) isTransfering = true;

		if (isTransfering)
		{
			Fail fail = TransferCards(cards);
			if (fail != Fail.Skip) return fail;
		}

		List<Card> remainingCards = new(cards);
		foreach (Card attackCard in tableCards)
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

		tableCards.Clear();

		Debug.Log($"Removing cards from {gamblerScripts[playerTurn].name}");

		gamblerScripts[playerTurn].cards.RemoveRange(cards);

		Debug.Log($"{gamblerScripts[playerTurn].name} has {gamblerScripts[playerTurn].cards.Count} cards left");

		ServeCards();

		isAttacking = false;

		int temp = (playerTurn + (isTransfer ? 0 : 1)) % gamblerScripts.Count;
		isTransfer = false;

		playerTurn = temp;
		DebugUIController.UpdateTurn(gamblerScripts[playerTurn].name, playerTurn);

		DebugUIController.UpdateAttack(tableCards);

		return Fail.None;
	}

	private Fail TransferCards(List<Card> cards)
	{
		if (cards[0].Price != tableCards[0].Price)
		{
			if (tableCards.Count > 1) return Fail.Illegal;
			return Fail.Skip;
		}

		Debug.Log($"{gamblerScripts[playerTurn].name} is transfering");

		tableCards.AddRange(cards);
		gamblerScripts[playerTurn].cards.RemoveRange(cards);

		playerTurn = (playerTurn + 1) % gamblerScripts.Count;
		DebugUIController.UpdateTurn(gamblerScripts[playerTurn].name, playerTurn);

		DebugUIController.UpdateAttack(tableCards);

		return Fail.None;
	}

	public void TakeCards()
	{
		Debug.Log($"{gamblerScripts[playerTurn].name} takes the cards");

		gamblerScripts[playerTurn].cards.AddRange(tableCards);
		tableCards.Clear();

		Debug.Log($"{gamblerScripts[playerTurn].name} has {gamblerScripts[playerTurn].cards.Count} cards left");

		ServeCards();

		isAttacking = false;
		playerTurn = (playerTurn + 1) % gamblerScripts.Count;
		DebugUIController.UpdateTurn(gamblerScripts[playerTurn].name, playerTurn);

		DebugUIController.UpdateAttack(tableCards);
	}

	public void ServeCards()
	{
		while (gamblerScripts[playerTurn].cards.Count < 6 && deck.Count > 0)
		{
			Debug.Log($"{gamblerScripts[playerTurn].name} refill {deck[0].Price} of {deck[0].Suit}s");
			gamblerScripts[playerTurn].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		for (int i = 0; i < gamblerScripts.Count - 2; i++)
		{
			GamblerScript gambler = gamblerScripts[(playerTurn + 2 + i) % gamblerScripts.Count];

			while (gambler.cards.Count < 6 && deck.Count > 0)
			{
				Debug.Log($"{gambler.name} refill {deck[0].Price} of {deck[0].Suit}s");
				gambler.cards.Add(deck[0]);
				deck.RemoveAt(0);
			}
		}

		while (gamblerScripts[(playerTurn + 1) % gamblerScripts.Count].cards.Count < 6 && deck.Count > 0)
		{
			Debug.Log($"{gamblerScripts[(playerTurn + 1) % gamblerScripts.Count].name} refill {deck[0].Price} of {deck[0].Suit}s");
			gamblerScripts[(playerTurn + 1) % gamblerScripts.Count].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		DebugUIController.UpdateDeck(deck);
	}

	public void LeaveGame(int playerId)
	{
		gamblerScripts.RemoveAt(playerId);

		DebugUIController.UpdateLeft(gamblerScripts.Count);

		playerTurn %= gamblerScripts.Count;
		DebugUIController.UpdateTurn(gamblerScripts[playerTurn].name, playerTurn);
	}

	public void EndGame()
	{
		foolPlayer = gamblerScripts[0].initialTurn;

		DebugUIController.UpdateLeft(0);

		gamblerScripts.Clear();
	}
}
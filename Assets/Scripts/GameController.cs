using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameController
{
	public readonly List<Card> tableCards = new();
	public readonly List<GamblerScript> gamblerScripts = new();

	List<Card> deck = new();

	public void InitiateGame()
	{
		/*
			Reset global flags
		**/
		GlobalState.Instance.isChooseCards = false;
		GlobalState.Instance.isGameReady = false;
		GlobalState.Instance.isAttacking = false;
		GlobalState.Instance.isTransfer = false;

		/*
			Issue new deck
		**/
		deck = DeckUtility.CreateDeck();

		/*
			Clear players and cards lists
		**/
		gamblerScripts.Clear();
		tableCards.Clear();

		/*
			Find players, sort and assign initial turn to each one
		**/
		List<GameObject> gamblers = new();
		GameObject.FindGameObjectsWithTag("Gambler", gamblers);

		gamblers.Sort((p1, p2) => Comparer<string>.Default.Compare(p1.name, p2.name));

		int idx = 0;
		foreach (GameObject gamblerObj in gamblers)
		{
			GamblerScript gamblerScript = gamblerObj.GetComponent<GamblerScript>();
			gamblerScripts.Add(gamblerScript);

			gamblerScript.enabled = true;
			gamblerScript.isAllowed = false;
			gamblerScript.initialTurn = idx;

			gamblerScript.cards.Clear();

			idx++;
		}

		/*
			Issue cards to each player
		**/
		for (int dealtCards = 6 * gamblers.Count; dealtCards > 0; dealtCards--)
		{
			gamblerScripts[dealtCards % gamblers.Count].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		/*
			Assign the trump card
		**/
		GlobalState.Instance.trumpCard = deck[0];
		deck.RemoveAt(0);

		// DEBUG
		GlobalState.Instance.DebugUIController.UpdateTrump($"{GlobalState.Instance.trumpCard.Price} of {GlobalState.Instance.trumpCard.Suit}s");
		GlobalState.Instance.DebugUIController.UpdateLeft(gamblerScripts.Count);
		// !DEBUG

		/*
			Assign the first turn player
		**/
		GlobalState.Instance.playerTurn = ((GlobalState.Instance.foolPlayer + 1) % gamblers.Count) ?? Random.Range(0, gamblers.Count);

		// DEBUG
		GlobalState.Instance.DebugUIController.UpdateTurn(gamblerScripts[GlobalState.Instance.playerTurn].name, GlobalState.Instance.playerTurn);
		GlobalState.Instance.DebugUIController.UpdateDeck(deck);
		// !DEBUG
	}

	public void StartGame()
	{
		TableView table = GameObject.FindGameObjectWithTag("Table").GetComponent<TableView>();

		GlobalState.Instance.AnimationOrchestrator.Enqueue(() => table.PlayStateAndWait("Base Layer.StayDown"));
		GlobalState.Instance.AnimationOrchestrator.Enqueue(() => table.PlayStateAndWait("Base Layer.SlideUp"));
		GlobalState.Instance.AnimationOrchestrator.Enqueue(() => table.PlayStateAndWait("Base Layer.StayUp"));

		GlobalState.Instance.AnimationOrchestrator.Enqueue(StartGameCoroutine);
	}

	private IEnumerator StartGameCoroutine()
	{
		GlobalState.Instance.isGameReady = true;

		yield break;
	}

	public Fail PlayCards(List<Card> cards)
	{
		if (GlobalState.Instance.isAttacking) return PlayDefend(cards);

		return PlayAttack(cards);
	}

	private Fail PlayAttack(List<Card> cards)
	{
		/*
			Check if all attack cards has the same price
		**/
		if (!cards.All(card => card.Price == cards[0].Price)) return Fail.Mismatch;

		// DEBUG
		Debug.Log($"{gamblerScripts[GlobalState.Instance.playerTurn].name} is attacking");
		Debug.Log($"Removing cards from {gamblerScripts[GlobalState.Instance.playerTurn].name}");
		// !DEBUG

		/*
			Move playing cards from player's hand to table
		**/
		tableCards.AddRange(cards);
		gamblerScripts[GlobalState.Instance.playerTurn].cards.RemoveRange(cards);

		// DEBUG
		Debug.Log($"{gamblerScripts[GlobalState.Instance.playerTurn].name} has {gamblerScripts[GlobalState.Instance.playerTurn].cards.Count} cards left");
		// !DEBUG

		/*
			Set attacking flag and move to the next player
		**/
		GlobalState.Instance.isAttacking = true;
		gamblerScripts[GlobalState.Instance.playerTurn].isAllowed = false;
		GlobalState.Instance.playerTurn = (GlobalState.Instance.playerTurn + 1) % gamblerScripts.Count;

		// DEBUG
		GlobalState.Instance.DebugUIController.UpdateTurn(gamblerScripts[GlobalState.Instance.playerTurn].name, GlobalState.Instance.playerTurn);
		GlobalState.Instance.DebugUIController.UpdateAttack(tableCards);
		// !DEBUG

		return Fail.None;
	}

	private Fail PlayDefend(List<Card> cards)
	{
		Debug.Log($"{gamblerScripts[GlobalState.Instance.playerTurn].name} is defending");

		/*
			Fast legalness check
		**/
		if (cards.Count > tableCards.Count) return Fail.TooMuch;
		if (cards.Count < tableCards.Count && cards.Count > 1) return Fail.NotEnough;

		/*
			If only one card played check if it's suitable for transfer move
		**/
		if (cards.Count == 1)
		{
			Fail fail = TransferCards(cards[0]);
			if (fail != Fail.Skip) return fail;
		}

		/*
			Check if played cards are legal
		**/
		List<Card> remainingCards = new(cards);
		foreach (Card attackCard in tableCards)
		{
			Card defendCard = remainingCards
				.Where(c => c.Suit == attackCard.Suit && (c.Price > attackCard.Price || c.Price == CardPrice.Ace && attackCard.Price == CardPrice.King))
				.OrderBy(c => c.Price)
				.FirstOrDefault();

			if (defendCard.Equals(default(Card)) && attackCard.Suit != GlobalState.Instance.trumpCard.Suit)
			{
				defendCard = remainingCards
					.Where(c => c.Suit == GlobalState.Instance.trumpCard.Suit)
					.OrderBy(c => c.Price)
					.FirstOrDefault();
			}

			if (defendCard.Equals(default(Card))) return Fail.Illegal;

			remainingCards.Remove(defendCard);
		}

		/*
			Beat cards
		**/
		tableCards.Clear();
		gamblerScripts[GlobalState.Instance.playerTurn].cards.RemoveRange(cards);

		// DEBUG
		Debug.Log($"Removing cards from {gamblerScripts[GlobalState.Instance.playerTurn].name}");
		Debug.Log($"{gamblerScripts[GlobalState.Instance.playerTurn].name} has {gamblerScripts[GlobalState.Instance.playerTurn].cards.Count} cards left");
		// !DEBUG

		/* 
			Issue new cards
		**/
		ServeCards();

		/*
			Reset attacking flag and move to the next player
		**/
		GlobalState.Instance.isAttacking = false;

		int temp = (GlobalState.Instance.playerTurn + (GlobalState.Instance.isTransfer ? 0 : 1)) % gamblerScripts.Count;
		GlobalState.Instance.isTransfer = false;

		gamblerScripts[GlobalState.Instance.playerTurn].isAllowed = false;
		GlobalState.Instance.playerTurn = temp;

		// DEBUG
		GlobalState.Instance.DebugUIController.UpdateTurn(gamblerScripts[GlobalState.Instance.playerTurn].name, GlobalState.Instance.playerTurn);
		GlobalState.Instance.DebugUIController.UpdateAttack(tableCards);
		// !DEBUG

		return Fail.None;
	}

	private Fail TransferCards(Card card)
	{
		/*
			Check if played card is suitable for transfer move otherwise check if it's possibly suitable for beating
		**/
		if (card.Price != tableCards[0].Price)
		{
			if (tableCards.Count > 1) return Fail.Illegal;
			return Fail.Skip;
		}

		// DEBUG
		Debug.Log($"{gamblerScripts[GlobalState.Instance.playerTurn].name} is transfering");
		// !DEBUG

		/*
			Move playing card from player's hand to table
		**/
		tableCards.Add(card);
		gamblerScripts[GlobalState.Instance.playerTurn].cards.Remove(card);

		/*
			Move to the next player
		**/
		gamblerScripts[GlobalState.Instance.playerTurn].isAllowed = false;
		GlobalState.Instance.playerTurn = (GlobalState.Instance.playerTurn + 1) % gamblerScripts.Count;

		// DEBUG
		GlobalState.Instance.DebugUIController.UpdateTurn(gamblerScripts[GlobalState.Instance.playerTurn].name, GlobalState.Instance.playerTurn);
		GlobalState.Instance.DebugUIController.UpdateAttack(tableCards);
		// !DEBUG

		return Fail.None;
	}

	public void TakeCards()
	{
		Debug.Log($"{gamblerScripts[GlobalState.Instance.playerTurn].name} takes the cards");

		/*
			Move played cards from table to player's hand
		**/
		gamblerScripts[GlobalState.Instance.playerTurn].cards.AddRange(tableCards);
		tableCards.Clear();

		Debug.Log($"{gamblerScripts[GlobalState.Instance.playerTurn].name} has {gamblerScripts[GlobalState.Instance.playerTurn].cards.Count} cards left");

		/*
			Issue new cards
		**/
		ServeCards();

		/*
			Reset attacking flag and move to the next player
		**/
		GlobalState.Instance.isAttacking = false;
		gamblerScripts[GlobalState.Instance.playerTurn].isAllowed = false;
		GlobalState.Instance.playerTurn = (GlobalState.Instance.playerTurn + 1) % gamblerScripts.Count;

		// DEBUG
		GlobalState.Instance.DebugUIController.UpdateTurn(gamblerScripts[GlobalState.Instance.playerTurn].name, GlobalState.Instance.playerTurn);
		GlobalState.Instance.DebugUIController.UpdateAttack(tableCards);
		// !DEBUG
	}

	public void ServeCards()
	{
		/*
			Issue cards to the current turn player
		**/
		while (gamblerScripts[GlobalState.Instance.playerTurn].cards.Count < 6 && deck.Count > 0)
		{
			// DEBUG
			Debug.Log($"{gamblerScripts[GlobalState.Instance.playerTurn].name} refill {deck[0].Price} of {deck[0].Suit}s");
			// !DEBUG

			gamblerScripts[GlobalState.Instance.playerTurn].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		/*
			Issue cards to the other players sans defending
		**/
		for (int i = 0; i < gamblerScripts.Count - 2; i++)
		{
			GamblerScript gambler = gamblerScripts[(GlobalState.Instance.playerTurn + 2 + i) % gamblerScripts.Count];

			while (gambler.cards.Count < 6 && deck.Count > 0)
			{
				// DEBUG
				Debug.Log($"{gambler.name} refill {deck[0].Price} of {deck[0].Suit}s");
				// !DEBUG

				gambler.cards.Add(deck[0]);
				deck.RemoveAt(0);
			}
		}

		/*
			Issue cards to the defending
		**/
		while (gamblerScripts[(GlobalState.Instance.playerTurn + 1) % gamblerScripts.Count].cards.Count < 6 && deck.Count > 0)
		{
			// DEBUG
			Debug.Log($"{gamblerScripts[(GlobalState.Instance.playerTurn + 1) % gamblerScripts.Count].name} refill {deck[0].Price} of {deck[0].Suit}s");
			// !DEBUG

			gamblerScripts[(GlobalState.Instance.playerTurn + 1) % gamblerScripts.Count].cards.Add(deck[0]);
			deck.RemoveAt(0);
		}

		// DEBUG
		GlobalState.Instance.DebugUIController.UpdateDeck(deck);
		// !DEBUG
	}

	public void LeaveGame(GamblerScript player)
	{
		/*
			Remove the player and update the turn
		**/
		player.isAllowed = false;
		player.enabled = false;

		gamblerScripts.Remove(player);

		GlobalState.Instance.playerTurn %= gamblerScripts.Count;

		/*
			If only one player left mark them as "fool" and end the game
		**/
		if (gamblerScripts.Count == 1)
		{
			GlobalState.Instance.foolPlayer = gamblerScripts[0].initialTurn;
			gamblerScripts[0].isAllowed = false;
			gamblerScripts[0].enabled = false;

			// DEBUG
			GlobalState.Instance.DebugUIController.UpdateLeft(0);
			Debug.Log($"{gamblerScripts[0].name} I'm a fool, players left: {GlobalState.Instance.GameController.gamblerScripts.Count}; cards left: {gamblerScripts[0].cards.Count}");
			// !DEBUG

			gamblerScripts.Clear();
			return;
		}

		// DEBUG
		GlobalState.Instance.DebugUIController.UpdateLeft(gamblerScripts.Count);
		GlobalState.Instance.DebugUIController.UpdateTurn(gamblerScripts[GlobalState.Instance.playerTurn].name, GlobalState.Instance.playerTurn);
		// !DEBUG
	}
}
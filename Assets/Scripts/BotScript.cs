using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BotScript : GamblerScript
{
	void Update()
	{
		// if (state.gamblerScripts.Count == 0 || !state.isGameReady) return;

		// if (state.gamblerScripts[state.PlayerTurn] != this) return;

		// currentTurn = state.PlayerTurn;

		// // If player is the last one
		// if (GlobalState.Instance.gamblerScripts.Count == 1)
		// {
		// 	Debug.Log($"{gameObject.name} I'm the Fool");

		// 	GlobalState.Instance.EndGame();

		// 	return;
		// }

		// // If player is making first move
		// if (GlobalState.Instance.isFirstTurn)
		// {
		// 	Dictionary<CardPrice, List<Card>> cardsByPrice = new();
		// 	foreach (Card card in cards)
		// 	{
		// 		if (!cardsByPrice.TryGetValue(card.Price, out var list)) cardsByPrice[card.Price] = new List<Card>();

		// 		cardsByPrice[card.Price].Add(card);
		// 	}

		// 	int randomIndex = Random.Range(0, cardsByPrice.Values.Count);
		// 	GlobalState.Instance.PlayFirstCard(cardsByPrice.Values.ElementAt(randomIndex));

		// 	cards.RemoveRange(cardsByPrice.Values.ElementAt(randomIndex));

		// 	// Check remaining cards and try quiting the game
		// 	QuitGame();

		// 	return;
		// }

		// // If player is attacking
		// if (GlobalState.Instance.attackCards.Count == 0)
		// {
		// 	Dictionary<CardPrice, List<Card>> cardsByPrice = new();
		// 	foreach (Card card in cards)
		// 	{
		// 		if (!cardsByPrice.TryGetValue(card.Price, out var list)) cardsByPrice[card.Price] = new List<Card>();

		// 		cardsByPrice[card.Price].Add(card);
		// 	}

		// 	int randomIndex = Random.Range(0, cardsByPrice.Values.Count);
		// 	GlobalState.Instance.PlayAttackCard(cardsByPrice.Values.ElementAt(randomIndex));

		// 	cards.RemoveRange(cardsByPrice.Values.ElementAt(randomIndex));

		// 	// Check remaining cards and try quiting the game
		// 	QuitGame();

		// 	return;
		// }

		// // If player is defending

		// bool unsuccessfulDef = false;

		// foreach (Card attackCard in GlobalState.Instance.attackCards)
		// {
		// 	Card defendCard = cards
		// 		.Where(c => c.Suit == attackCard.Suit && c.Price > attackCard.Price)
		// 		.OrderBy(c => c.Price)
		// 		.FirstOrDefault();

		// 	if (defendCard.Equals(default(Card)) && attackCard.Suit != GlobalState.Instance.trumpCard.Suit)
		// 	{
		// 		defendCard = cards
		// 			.Where(c => c.Suit == GlobalState.Instance.trumpCard.Suit)
		// 			.OrderBy(c => c.Price)
		// 			.FirstOrDefault();
		// 	}

		// 	if (defendCard.Equals(default(Card)))
		// 	{
		// 		unsuccessfulDef = true;
		// 		break;
		// 	}

		// 	GlobalState.Instance.PlayDefendCard(defendCard);
		// 	cards.Remove(defendCard);

		// 	Debug.Log($"{gameObject.name} play {defendCard.Price} of {defendCard.Suit}s");
		// }

		// if (unsuccessfulDef)
		// {
		// 	cards.RemoveRange(GlobalState.Instance.TakeCards());

		// 	// Check remaining cards and try quiting the game
		// 	QuitGame();

		// 	return;
		// }

		// GlobalState.Instance.BeatCards();

		// // Check remaining cards and try quiting the game
		// QuitGame();



		// if (state.isAttacking)
		// {
		// 	Debug.Log($"{name} defending, players left: {state.gamblerScripts.Count}");

		// 	bool unsuccessfulDef = false;

		// 	foreach (Card attackCard in state.attackCards)
		// 	{
		// 		Card defendCard = cards
		// 			.Where(c => c.Suit == attackCard.Suit && c.Price > attackCard.Price)
		// 			.OrderBy(c => c.Price)
		// 			.FirstOrDefault();

		// 		if (defendCard.Equals(default(Card)) && attackCard.Suit != state.trumpCard.Suit)
		// 		{
		// 			defendCard = cards
		// 				.Where(c => c.Suit == state.trumpCard.Suit)
		// 				.OrderBy(c => c.Price)
		// 				.FirstOrDefault();
		// 		}

		// 		if (defendCard.Equals(default(Card)))
		// 		{
		// 			unsuccessfulDef = true;

		// 			selectedCards.Clear();

		// 			break;
		// 		}

		// 		selectedCards.Add(defendCard);
		// 	}

		// 	if (unsuccessfulDef)
		// 	{
		// 		state.TakeCards();
		// 	}
		// 	else
		// 	{
		// 		state.PlayCards(selectedCards);
		// 	}

		// 	return;
		// }

		// Debug.Log($"{name} attaking, players left: {state.gamblerScripts.Count}");

		// Dictionary<CardPrice, List<Card>> cardsByPrice = new();
		// foreach (Card card in cards)
		// {
		// 	if (!cardsByPrice.TryGetValue(card.Price, out var list)) cardsByPrice[card.Price] = new List<Card>();

		// 	cardsByPrice[card.Price].Add(card);
		// }

		// int randomIndex = Random.Range(0, cardsByPrice.Values.Count);
		// state.PlayCards(cardsByPrice.Values.ElementAt(randomIndex));

		// return;
	}
}
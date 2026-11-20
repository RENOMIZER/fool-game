using System.Collections.Generic;
using System.Linq;
using UnityEngine;

partial class GamblerController
{
	private GameController gameController;

	void BotBehaviour()
	{
		if (gameController == null) return;

		if (gameController.IsAttacking)
		{
			Debug.Log($"{name} is deffending");

			bool unsuccessfulDef = false;

			List<Card> remainingCards = new(_cards);
			foreach (Card attackCard in gameController.tableCards)
			{
				Card defendCard = remainingCards
					.Where(c => c.Suit == attackCard.Suit && (c.Price > attackCard.Price || c.Price == CardPrice.Ace && attackCard.Price == CardPrice.King))
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (defendCard.Equals(default(Card)) && attackCard.Suit != gameController.TrumpCard.Suit)
				{
					defendCard = remainingCards
						.Where(c => c.Suit == gameController.TrumpCard.Suit)
						.OrderBy(c => c.Price)
						.FirstOrDefault();
				}

				if (defendCard.Equals(default(Card)))
				{
					unsuccessfulDef = true;
					break;
				}

				selectedCards.Add(defendCard);
				remainingCards.Remove(defendCard);
			}

			if (unsuccessfulDef)
			{
				selectedCards.Clear();

				Card transferCard = _cards
					.Where(c => c.Price == gameController.tableCards[0].Price)
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (transferCard.Equals(default(Card)))
				{
					gameController.TakeCards(this);
				}
				else
				{
					selectedCards.Add(transferCard);
					gameController.PlayCards(selectedCards, this);
				}
			}
			else
			{
				gameController.PlayCards(selectedCards, this);
			}

			selectedCards.Clear();

			CheckForExit(gameController);

			return;
		}

		Debug.Log($"{name} is attacking");

		Dictionary<CardPrice, List<Card>> cardsByPrice = new();
		foreach (Card card in _cards)
		{
			if (!cardsByPrice.TryGetValue(card.Price, out var list)) cardsByPrice[card.Price] = new List<Card>();

			cardsByPrice[card.Price].Add(card);
		}

		int randomIndex = Random.Range(0, cardsByPrice.Values.Count);
		gameController.PlayCards(cardsByPrice.Values.ElementAt(randomIndex), this);

		selectedCards.Clear();

		CheckForExit(gameController);

		return;
	}

	void PlayerBehaviour()
	{

	}

	public void OnHumanCardPlayed(Card card, bool isSelected)
	{
		if (gameController == null) return;

		if (!isSelected)
		{
			selectedCards.Add(card);
		}

		Fail fail = gameController.PlayCards(selectedCards, this);

		if (fail != Fail.None)
		{
			Debug.Log($"Card play failed: {fail}");

			foreach (var cardObject in spawnedCards.Values)
			{
				cardObject.GetComponent<CardController>().ResetCardState();
			}
		}
		else
		{
			CheckForExit(gameController);

			IsAllowed = false;
		}

		selectedCards.Clear();
	}
}
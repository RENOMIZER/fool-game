using System.Collections.Generic;
using System.Linq;

partial class GamblerScript
{
	void BotBehaviour()
	{
		if (GlobalState.Instance.isAttacking)
		{
			bool unsuccessfulDef = false;

			List<Card> remainingCards = new(cards);
			foreach (Card attackCard in GlobalState.Instance.GameController.tableCards)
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

				Card transferCard = cards
					.Where(c => c.Price == GlobalState.Instance.GameController.tableCards[0].Price)
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (transferCard.Equals(default(Card)))
				{
					// StartCoroutine(ExecutePlayCardsRoutine(() => GlobalState.Instance.GameController.TakeCards(), PlayerAnimation.Take));
					GlobalState.Instance.GameController.TakeCards();
				}
				else
				{
					selectedCards.Add(transferCard);
					// StartCoroutine(ExecutePlayCardsRoutine(() => GlobalState.Instance.GameController.PlayCards(selectedCards), PlayerAnimation.Transfer));
					GlobalState.Instance.GameController.PlayCards(selectedCards);
				}
			}
			else
			{
				// StartCoroutine(ExecutePlayCardsRoutine(() => GlobalState.Instance.GameController.PlayCards(selectedCards), PlayerAnimation.Play));
				GlobalState.Instance.GameController.PlayCards(selectedCards);
			}

			selectedCards.Clear();

			QuitGame();

			return;
		}

		Dictionary<CardPrice, List<Card>> cardsByPrice = new();
		foreach (Card card in cards)
		{
			if (!cardsByPrice.TryGetValue(card.Price, out var list)) cardsByPrice[card.Price] = new List<Card>();

			cardsByPrice[card.Price].Add(card);
		}

		int randomIndex = UnityEngine.Random.Range(0, cardsByPrice.Values.Count);
		// StartCoroutine(ExecutePlayCardsRoutine(() => GlobalState.Instance.GameController.PlayCards(cardsByPrice.Values.ElementAt(randomIndex)), PlayerAnimation.Play));
		GlobalState.Instance.GameController.PlayCards(cardsByPrice.Values.ElementAt(randomIndex));

		selectedCards.Clear();

		QuitGame();

		return;
	}

	void PlayerBehaviour()
	{
		GlobalState.Instance.isChooseCards = true;
		GlobalState.Instance.humanPlayer = GlobalState.Instance.playerTurn;
	}
}
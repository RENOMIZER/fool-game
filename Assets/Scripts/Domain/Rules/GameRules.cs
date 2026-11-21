using System.Collections.Generic;
using System.Linq;

public static class GameRules
{
	public static Fail CheckAttackLegal(List<Card> cards)
	{
		foreach (Card card in cards)
		{
			if (card.Price != cards[0].Price) return Fail.Mismatch;
		}

		return Fail.None;
	}

	public static Fail CheckDefendLegal(List<Card> playerCards, List<Card> tableCards, Card trumpCard)
	{
		if (playerCards.Count > tableCards.Count) return Fail.TooMuch;
		if (playerCards.Count < tableCards.Count && playerCards.Count > 1) return Fail.NotEnough;

		List<Card> remainingCards = new(playerCards);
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

		return Fail.None;
	}

	public static Fail CheckTransferLegal(Card card, List<Card> tableCards)
	{
		if (card.Price != tableCards[0].Price)
		{
			if (tableCards.Count > 1) return Fail.Illegal;
			return Fail.Skip;
		}

		return Fail.None;
	}
}
using System;
using System.Collections.Generic;

public static class DeckUtility
{
	public static List<Card> CreateDeck()
	{
		List<Card> deck = new();

		foreach (CardSuit suit in Enum.GetValues(typeof(CardSuit)))
		{
			foreach (CardPrice rank in Enum.GetValues(typeof(CardPrice)))
			{
				deck.Add(new Card(suit, rank));
			}
		}

		deck.Shuffle();

		return deck;
	}

	public static string CardsToString(List<Card> cards)
	{
		string str = "";

		cards.ForEach((card) =>
		{
			str += $"{card.Price} of {card.Suit}s\n";
		});

		return str;
	}

	public static void Shuffle<T>(this IList<T> list)
	{
		for (int i = list.Count - 1; i > 0; i--)
		{
			int randomIndex = UnityEngine.Random.Range(0, i + 1);
			(list[i], list[randomIndex]) = (list[randomIndex], list[i]);
		}
	}
}
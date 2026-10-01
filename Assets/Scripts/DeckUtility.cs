using System;
using System.Collections.Generic;

public static class DeckUtility
{
  public static List<Card> CreateDeck()
  {
    List<Card> deck = new(52);

    foreach (CardSuit suit in Enum.GetValues(typeof(CardSuit)))
    {
      foreach (CardPrice rank in Enum.GetValues(typeof(CardPrice)))
      {
        deck.Add(new Card(suit, rank));
      }
    }

    return deck;
  }

  public static void Shuffle<T>(this IList<T> list)
  {
    for (int i = list.Count - 1; i > 0; i--)
    {
      int randomIndex = UnityEngine.Random.Range(0, i + 1);
      (list[i], list[randomIndex]) = (list[randomIndex], list[i]); // C# Tuple swap
    }
  }
}
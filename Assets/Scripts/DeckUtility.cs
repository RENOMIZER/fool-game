using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

public static class DeckUtility
{
  public static ObservableCollection<Card> CreateDeck()
  {
    ObservableCollection<Card> deck = new();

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
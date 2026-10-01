using System;

[Serializable]
public struct Card
{
  public CardSuit Suit { get; private set; }
  public CardPrice Price { get; private set; }

  public Card(CardSuit _suit, CardPrice _price)
  {
    Suit = _suit;
    Price = _price;
  }
}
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

	public static bool operator ==(Card left, Card right)
	{
		return left.Price == right.Price && right.Price == left.Price;
	}

	public static bool operator !=(Card left, Card right)
	{
		return left.Price != right.Price || right.Price != left.Price;
	}

	public override readonly bool Equals(object o)
	{
		if (o is Card card)
		{
			return Suit == card.Suit && Price == card.Price;
		}

		return false;
	}
	public override readonly int GetHashCode()
	{
		return Suit.GetHashCode() ^ Price.GetHashCode();
	}
}
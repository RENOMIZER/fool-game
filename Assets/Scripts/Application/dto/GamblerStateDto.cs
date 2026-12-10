using System;
using System.Collections.Generic;

[Serializable]
public class GamblerStateDto
{
	public bool isAllowed;
	public bool isBot;
	public string name;

	public List<Card> cards;
	public List<Card> selectedCards;

	override public string ToString()
	{
		string s = "";

		s += $"Name: {name}\n";
		s += $"IsBot: {isBot}\n";
		s += $"IsAllowed: {isAllowed}\n";

		s += "Cards: {\n";
		foreach (var card in cards)
		{
			s += $"\t{card.Price} of {card.Suit}s\n";
		}
		s += "}\n";

		s += "SelectedCards: {\n";
		foreach (var card in selectedCards)
		{
			s += $"\t{card.Price} of {card.Suit}s\n";
		}
		s += "}\n";

		return s;
	}
}
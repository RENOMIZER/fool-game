using System;
using System.Collections.Generic;

[Serializable]
public class GameStateDto
{
	public int playerTurn;
	public bool isTransfer;
	public bool isAttacking;
	public int foolPlayerIndex;
	public Card trumpCard;
	public List<Card> deck;
	public List<Card> tableCards;
	public List<string> activeGamblers;
	public List<GamblerStateDto> allGamblers;

	public override string ToString()
	{
		string s = "";

		s += $"PlayerTurn: {playerTurn}\n";
		s += $"IsAttacking: {isAttacking}\n";
		s += $"IsTransfer: {isTransfer}\n";
		s += $"FoolPlayerIndex: {foolPlayerIndex}\n";

		s += $"TrumpCard: {trumpCard.Price} of {trumpCard.Suit}s\n";

		s += "Deck: {\n";
		foreach (var card in deck)
		{
			s += $"\t{card.Price} of {card.Suit}s\n";
		}
		s += "}\n";

		s += "TableCards: {\n";
		foreach (var card in tableCards)
		{
			s += $"\t{card.Price} of {card.Suit}s\n";
		}
		s += "}\n";

		s += "ActiveGambers:\n\t";
		foreach (var gambler in activeGamblers)
		{
			s += gambler + "; ";
		}
		s += "\n";

		s += "AllGamblers:\n\n";
		foreach (var gambler in allGamblers)
		{
			s += gambler.ToString() + "\n";
		}

		return s;
	}
}
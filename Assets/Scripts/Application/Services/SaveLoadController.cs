using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

static public class SaveLoadController
{
	private const int FormatVersion = 1;

#if UNITY_STANDALONE_LINUX
	static readonly string savePath = $"{Environment.GetEnvironmentVariable("HOME")}/.local/share/fool-game/";
#elif UNITY_STANDALONE_WIN
	static readonly string savePath = $"";
#endif

	static readonly string saveFile = "save.dat";

	static public void SaveData(GameStateDto dto)
	{
		Directory.CreateDirectory(savePath);

		FileStream fs = new(savePath + saveFile, FileMode.Create);
		BinaryWriter w = new(fs);

		w.Write(FormatVersion);

		w.Write(dto.playerTurn);
		w.Write(dto.isAttacking);
		w.Write(dto.isTransfer);
		w.Write(dto.foolPlayerIndex);

		WriteCard(w, dto.trumpCard);

		WriteCardList(w, dto.deck);
		WriteCardList(w, dto.tableCards);

		w.Write(dto.activeGamblers.Count);
		foreach (var gamblerName in dto.activeGamblers)
		{
			w.Write(gamblerName);
		}

		w.Write(dto.allGamblers.Count);
		foreach (var gambler in dto.allGamblers)
		{
			w.Write(gambler.name);
			w.Write(gambler.isBot);
			w.Write(gambler.isAllowed);

			WriteCardList(w, gambler.cards);
			WriteCardList(w, gambler.selectedCards);
		}

		w.Close();
		fs.Close();
	}

	public static GameStateDto LoadData()
	{
		if (!File.Exists(savePath + saveFile)) throw new FileNotFoundException("Файл сохранения не найден.", savePath + saveFile);

		FileStream fs = new(savePath + saveFile, FileMode.Open);
		BinaryReader r = new(fs);

		int version = r.ReadInt32();
		if (version != FormatVersion) throw new InvalidDataException($"Неподдерживаемая версия файла сохранения: {version}");

		GameStateDto dto = new()
		{
			playerTurn = r.ReadInt32(),
			isAttacking = r.ReadBoolean(),
			isTransfer = r.ReadBoolean(),
			foolPlayerIndex = r.ReadInt32(),
			trumpCard = ReadCard(r),
			deck = ReadCardList(r),
			tableCards = ReadCardList(r),
			activeGamblers = new(),
			allGamblers = new()
		};

		int activeGamblersCount = r.ReadInt32();
		for (int i = 0; i < activeGamblersCount; i++)
		{
			dto.activeGamblers.Add(r.ReadString());
		}

		int allGamblersCount = r.ReadInt32();
		for (int i = 0; i < allGamblersCount; i++)
		{
			dto.allGamblers.Add(new()
			{
				name = r.ReadString(),
				isBot = r.ReadBoolean(),
				isAllowed = r.ReadBoolean(),
				cards = ReadCardList(r),
				selectedCards = ReadCardList(r)
			});
		}

		r.Close();
		fs.Close();

		return dto;
	}

	public static bool IsSaveDataAvailable()
	{
		return File.Exists(savePath + saveFile);
	}

	private static void WriteCard(BinaryWriter w, Card card)
	{
		w.Write((int)card.Suit);
		w.Write((int)card.Price);
	}

	private static void WriteCardList(BinaryWriter w, List<Card> cards)
	{
		w.Write(cards.Count);
		foreach (var card in cards)
		{
			WriteCard(w, card);
		}
	}

	private static Card ReadCard(BinaryReader r)
	{
		return new((CardSuit)r.ReadInt32(), (CardPrice)r.ReadInt32());
	}

	private static List<Card> ReadCardList(BinaryReader r)
	{
		List<Card> cards = new();

		int cardsCount = r.ReadInt32();
		for (int i = 0; i < cardsCount; i++)
		{
			cards.Add(ReadCard(r));
		}

		return cards;
	}
}
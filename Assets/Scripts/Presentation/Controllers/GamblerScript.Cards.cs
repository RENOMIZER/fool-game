using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class GamblerScript
{
	void SpawnCard(Card card)
	{
		GameObject cardObject = Instantiate(cardPrefab, handPivot);
		CardScript cardScript = cardObject.GetComponent<CardScript>();
		Renderer cardRenderer = cardObject.GetComponentInChildren<Renderer>();

		spawnedCards.Add(card, cardObject);
		spawnedCards[card].name = $"{card.Price} of {card.Suit}s";

		string path = $"Textures/Cards/{card.Price}_of_{card.Suit}s";
		Texture texture = Resources.Load<Texture>(path);

		if (cardRenderer != null && texture != null)
		{
			cardRenderer.material.mainTexture = texture;
		}

		if (!IsBot) cardScript.playerScript = this;

		cardScript.card = card;
		cardScript.enabled = true;

		RearrangeCards();
	}

	void FlushCards()
	{
		foreach (var cardObj in spawnedCards.Values)
		{
			if (cardObj != null) Destroy(cardObj);
		}
		spawnedCards.Clear();
	}

	void RearrangeCards()
	{
		int cardCount = spawnedCards.Count;
		float handWidth = 0.25f;
		float cardGap = cardCount > 1 ? handWidth / (cardCount - 1) : 0f;

		Debug.Log($"Rearanging cards of {Name}. Cards: {CardsToString(_cards.ToList())}");

		int idx = 0;
		foreach (var kvp in spawnedCards)
		{
			if (idx >= cardCount) break;

			if (kvp.Value.TryGetComponent<CardMovement>(out var cardMovement))
			{
				cardMovement.MoveLocal(new Vector3(
					cardGap * idx - cardGap * (cardCount - 1) / 2,
					0.0001f * idx,
					0
				));
			}

			idx++;
		}
	}

	private string CardsToString(List<Card> cards)
	{
		string str = "";

		cards.ForEach((card) =>
		{
			str += $"{card.Price} of {card.Suit}s\n";
		});

		return str;
	}
}
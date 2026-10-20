using System.Linq;
using UnityEngine;

partial class GamblerScript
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

		if (texture == null)
		{
			Debug.LogError($"Failed to load card texture at Resources/{path}");
			return;
		}

		if (cardRenderer == null)
		{
			Debug.LogError("No Renderer found on the card or its children.");
			return;
		}

		cardRenderer.material.mainTexture = texture;

		if (!isBot) cardScript.playerScript = this;

		cardScript.card = card;
		cardScript.enabled = true;

		RearrangeCards();
	}

	void DeleteCard(Card card)
	{
		Destroy(spawnedCards[card]);

		spawnedCards.Remove(card);

		RearrangeCards();
	}

	void FlushCards()
	{
		foreach (var card in spawnedCards.Values) Destroy(card);
		spawnedCards.Clear();
	}

	void RearrangeCards()
	{
		CardScript cardScript;
		int cardCount = cards.Count;

		float handWidth = 0.25f;
		float cardGap = cardCount > 1 ? handWidth / (cardCount - 1) : 0f;

		for (int idx = 0; idx < spawnedCards.Count; idx++)
		{
			cardScript = spawnedCards.Values.ElementAt(idx).GetComponent<CardScript>();

			cardScript.targetLocalPosition = new Vector3(
				cardGap * idx - cardGap * (cardCount - 1) / 2,
				0.0001f * idx,
				0
			);
		}
	}
}
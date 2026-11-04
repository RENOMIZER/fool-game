using UnityEngine;

public partial class GamblerScript
{
	void SpawnCard(Card card)
	{
		GameObject cardObject = Instantiate(cardPrefab, handPivot);
		CardScript cardScript = cardObject.GetComponent<CardScript>();
		Renderer cardRenderer = cardObject.GetComponentInChildren<Renderer>();

		SpawnedCards.Add(card, cardObject);
		SpawnedCards[card].name = $"{card.Price} of {card.Suit}s";

		string path = $"Textures/Cards/{card.Price}_of_{card.Suit}s";
		Texture texture = Resources.Load<Texture>(path);

		if (cardRenderer != null && texture != null)
		{
			cardRenderer.materials[2].SetTexture("_BaseMap", texture);
		}

		if (!IsBot) cardScript.playerScript = this;

		cardScript.card = card;
		cardScript.enabled = true;

		RearrangeCards();
	}

	void FlushCards()
	{
		foreach (var cardObj in SpawnedCards.Values)
		{
			if (cardObj != null) Destroy(cardObj);
		}
		SpawnedCards.Clear();
	}

	public void RearrangeCards()
	{
		int cardCount = SpawnedCards.Count;
		float handWidth = 0.25f;
		float cardGap = cardCount > 1 ? handWidth / (cardCount - 1) : 0f;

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
}
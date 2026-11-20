using UnityEngine;

public partial class GamblerController
{
	private AudioController audioController;

	void SpawnCard(Card card)
	{
		GameObject cardObject = Instantiate(cardPrefab, handPivot);
		CardController cardController = cardObject.GetComponent<CardController>();
		Renderer cardRenderer = cardObject.GetComponentInChildren<Renderer>();

		spawnedCards.Add(card, cardObject);
		spawnedCards[card].name = $"{card.Price} of {card.Suit}s";

		string path = $"Textures/Cards/{card.Price}_of_{card.Suit}s";
		Texture texture = Resources.Load<Texture>(path);

		if (texture != null) cardRenderer?.materials[2].SetTexture("_BaseMap", texture);

		cardController.Init(this, card, audioController);

		RearrangeCards();
	}

	private void DestroyCards()
	{
		foreach (var cardObj in spawnedCards.Values)
		{
			if (cardObj != null) Destroy(cardObj);
		}
		spawnedCards.Clear();
	}

	public void RearrangeCards()
	{
		int cardCount = spawnedCards.Count;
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
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using UnityEngine;

public class GamblerScript : MonoBehaviour
{
	protected const float CARD_GAP = 0.1f;
	protected const float CARD_ROTATION = 5f;
	protected GlobalState state = GlobalState.Instance;

	[NonSerialized] public RangeObservableCollection<Card> cards = new();
	[NonSerialized] public Dictionary<Card, GameObject> spawnedCards = new();
	public GameObject cardPrefab;
	public Transform handPivot;

	[SerializeField] public bool isBot;
	public int initialTurn;
	public int currentTurn;

	void Awake()
	{
		if (isBot) DestroyImmediate(GetComponent<PlayerScript>());
		else DestroyImmediate(GetComponent<BotScript>());
	}

	void OnEnable() { cards.CollectionChanged += OnHandChanged; }

	void OnDisable() { cards.CollectionChanged -= OnHandChanged; }

	void OnHandChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
			case NotifyCollectionChangedAction.Add:
				foreach (Card newCard in e.NewItems) SpawnCard(newCard);
				break;

			case NotifyCollectionChangedAction.Remove:
				foreach (Card removedCard in e.OldItems) DeleteCard(removedCard);
				break;

			case NotifyCollectionChangedAction.Reset:
				FlushCards();
				break;
		}
	}

	void SpawnCard(Card card)
	{
		GameObject cardObject = Instantiate(cardPrefab, handPivot);
		CardScript cardScript = cardObject.GetComponent<CardScript>();

		spawnedCards.Add(card, cardObject);

		cardObject.GetComponentInChildren<TMPro.TextMeshPro>().text = spawnedCards[card].name = $"{card.Price} of {card.Suit}s";

		if (isBot) cardScript.enabled = false;
		else
		{
			cardScript.card = card;
			cardScript.playerScript = (PlayerScript)this;
		}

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
		foreach (var card_object in spawnedCards) Destroy(card_object.Value);
		spawnedCards.Clear();
	}

	void RearrangeCards()
	{
		Transform cardTransform;

		for (int idx = 0; idx < cards.Count; idx++)
		{
			cardTransform = spawnedCards.Values.ElementAt(idx).GetComponent<Transform>();
			cardTransform.localPosition = new Vector3(CARD_GAP * idx - CARD_GAP * (cards.Count - 1) / 2, 0.01f * idx, 0.05f * GetMiddleWeightParabola(idx, cards.Count));
			cardTransform.localRotation = Quaternion.Euler(0, CARD_ROTATION * idx - CARD_ROTATION * (cards.Count - 1) / 2, 0);
		}
	}

	protected void QuitGame()
	{
		if (cards.Count == 0)
		{
			Debug.Log($"{gameObject.name} I'm out");

			GlobalState.Instance.LeaveGame(currentTurn);

			return;
		}
	}

	float GetMiddleWeightParabola(int x, int y)
	{
		if (y <= 1) return 1f;
		float normalized = (2f * x - (y - 1)) / (y - 1);
		return 1f - (normalized * normalized);
	}
}
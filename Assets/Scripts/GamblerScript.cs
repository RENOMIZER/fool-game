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
	public readonly List<Card> selectedCards = new();
	public GameObject cardPrefab;
	public Transform handPivot;

	[SerializeField] public bool isBot;
	public int initialTurn;
	public int currentTurn;

	delegate void UpdateBehavior();
	UpdateBehavior updateBehavior;

	void Awake()
	{
		if (isBot) updateBehavior = BotBehaviour;
		else updateBehavior = PlayerBehaviour;
	}

	void Update() { updateBehavior(); }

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
		foreach (var card in spawnedCards.Values) Destroy(card);
		spawnedCards.Clear();
	}

	void RearrangeCards()
	{
		Transform cardTransform;

		for (int idx = 0; idx < spawnedCards.Count; idx++)
		{
			cardTransform = spawnedCards.Values.ElementAt(idx).GetComponent<Transform>();
			cardTransform.SetLocalPositionAndRotation(
				new Vector3(CARD_GAP * idx - CARD_GAP * (cards.Count - 1) / 2, 0.01f * idx, 0.05f * GetMiddleWeightParabola(idx, cards.Count)), 
				Quaternion.Euler(0, CARD_ROTATION * idx - CARD_ROTATION * (cards.Count - 1) / 2, 0));
        }
	}

	void QuitGame()
	{
		if (cards.Count == 0)
		{
			GlobalState.Instance.LeaveGame(currentTurn);

			enabled = false;
			
			Debug.Log($"{gameObject.name} I'm out, players left: {GlobalState.Instance.gamblerScripts.Count}; cards left: {cards.Count}");	

			return;
		}
	}

	float GetMiddleWeightParabola(int x, int y)
	{
		if (y <= 1) return 1f;
		float normalized = (2f * x - (y - 1)) / (y - 1);
		return 1f - (normalized * normalized);
	}

	void PlayerBehaviour()
	{

	}

	void BotBehaviour()
	{
		if (GlobalState.Instance.gamblerScripts.Count == 0 || !GlobalState.Instance.isGameReady) return;

		if (GlobalState.Instance.gamblerScripts[GlobalState.Instance.PlayerTurn] != this) return;

		if (GlobalState.Instance.gamblerScripts.Count == 1) {
			Debug.Log($"{gameObject.name} I'm a fool, players left: {GlobalState.Instance.gamblerScripts.Count}; cards left: {cards.Count}");
			GlobalState.Instance.EndGame();
			enabled = false;
			return;	
		};

		Debug.Log($"{gameObject.name} my turn, players left: {GlobalState.Instance.gamblerScripts.Count}; cards left: {cards.Count}");

		currentTurn = GlobalState.Instance.PlayerTurn;

		if (GlobalState.Instance.isAttacking)
		{
			bool unsuccessfulDef = false;

			foreach (Card attackCard in GlobalState.Instance.attackCards)
			{
				Card defendCard = cards
					.Where(c => c.Suit == attackCard.Suit && c.Price > attackCard.Price)
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (defendCard.Equals(default(Card)) && attackCard.Suit != GlobalState.Instance.trumpCard.Suit)
				{
					defendCard = cards
						.Where(c => c.Suit == GlobalState.Instance.trumpCard.Suit)
						.OrderBy(c => c.Price)
						.FirstOrDefault();
				}

				if (defendCard.Equals(default(Card)))
				{
					unsuccessfulDef = true;

					selectedCards.Clear();

					break;
				}

				selectedCards.Add(defendCard);
			}

			if (unsuccessfulDef)
			{
				GlobalState.Instance.TakeCards();
			}
			else
			{
				GlobalState.Instance.PlayCards(selectedCards);
			}

			QuitGame();

			return;
		}

		Dictionary<CardPrice, List<Card>> cardsByPrice = new();
		foreach (Card card in cards)
		{
			if (!cardsByPrice.TryGetValue(card.Price, out var list)) cardsByPrice[card.Price] = new List<Card>();

			cardsByPrice[card.Price].Add(card);
		}

		int randomIndex = UnityEngine.Random.Range(0, cardsByPrice.Values.Count);
		GlobalState.Instance.PlayCards(cardsByPrice.Values.ElementAt(randomIndex));

		QuitGame();

		return;
	}
}
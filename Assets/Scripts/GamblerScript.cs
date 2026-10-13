using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class GamblerScript : MonoBehaviour
{
	const float CARD_GAP = 0.05f;
	const float CARD_ROTATION = 7.5f;

	[NonSerialized] public RangeObservableCollection<Card> cards = new();
	[SerializeField] public Dictionary<Card, GameObject> spawnedCards = new();
	public List<Card> selectedCards = new();
	public GameObject cardPrefab;
	public GameObject cameraRoot;
	public Transform handPivot;

	public bool isBot;
	public int initialTurn;
	public int currentTurn;

	delegate void UpdateBehavior();
	UpdateBehavior updateBehavior;

	static WaitForSeconds _waitForSeconds0_7 = new(0.7f);
	static Vector3 defaultCameraRotation = new(36.512f, 0, 0);
	static Vector2 screenDimensions = new(Screen.width, Screen.height);
	static readonly float smoothSpeed = 10f;

	static InputAction viewAround;

	void Awake()
	{
		if (isBot) updateBehavior = BotBehaviour;
		else
		{
			updateBehavior = PlayerBehaviour;
			viewAround = InputSystem.actions.FindAction("view");
		}
	}

	void Update()
	{
		if (!isBot) PlayerLookArround();

		if (GlobalState.Instance.gamblerScripts.Count == 0 || !GlobalState.Instance.isGameReady || GlobalState.Instance.isAnimating) return;

		if (GlobalState.Instance.gamblerScripts[GlobalState.Instance.PlayerTurn] != this) return;

		if (GlobalState.Instance.gamblerScripts.Count == 1)
		{
			Debug.Log($"{gameObject.name} I'm a fool, players left: {GlobalState.Instance.gamblerScripts.Count}; cards left: {cards.Count}");
			GlobalState.Instance.EndGame();
			enabled = false;
			return;
		}

		if (isBot) Debug.Log($"{gameObject.name} my turn, players left: {GlobalState.Instance.gamblerScripts.Count}; cards left: {cards.Count}");

		currentTurn = GlobalState.Instance.PlayerTurn;

		updateBehavior();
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

		for (int idx = 0; idx < spawnedCards.Count; idx++)
		{
			cardScript = spawnedCards.Values.ElementAt(idx).GetComponent<CardScript>();

			cardScript.targetLocalPosition = new Vector3(
				CARD_GAP * idx - CARD_GAP * (cards.Count - 1) / 2,
				0.001f * idx,
				0.005f * GetMiddleWeightParabola(idx, cards.Count) * cards.Count
			);

			cardScript.targetLocalRotation = Quaternion.Euler(
				0,
				(CARD_ROTATION * idx - CARD_ROTATION * (cards.Count - 1) / 2) * cards.Count * 0.2f,
				0
			);
		}
	}

	public void QuitGame()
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

	void PlayerLookArround()
	{
		Quaternion targetRotation;

		if (viewAround.IsPressed())
		{

			Vector2 normalizedMouse = (Mouse.current.position.ReadValue() - screenDimensions / 2) / screenDimensions * 2;
			normalizedMouse.x = Mathf.Clamp(normalizedMouse.x, -1, 1);
			normalizedMouse.y = Mathf.Clamp(normalizedMouse.y, -1, 1) * -1;

			targetRotation = Quaternion.Euler(
				defaultCameraRotation.x + normalizedMouse.y * (normalizedMouse.y > 0 ? 30 : 50),
				defaultCameraRotation.y + normalizedMouse.x * 50, 0);

			Debug.Log($"X: {normalizedMouse.x}, Y: {normalizedMouse.y}");
		}
		else
		{
			targetRotation = Quaternion.Euler(defaultCameraRotation);
		}

		cameraRoot.transform.rotation = Quaternion.Slerp(cameraRoot.transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);
	}

	void PlayerBehaviour()
	{
		GlobalState.Instance.isChooseCards = true;
		GlobalState.Instance.humanPlayer = currentTurn;
	}

	void BotBehaviour()
	{
		if (GlobalState.Instance.isAnimating) return;

		if (GlobalState.Instance.isAttacking)
		{
			bool unsuccessfulDef = false;

			List<Card> remainingCards = new(cards);
			foreach (Card attackCard in GlobalState.Instance.attackCards)
			{
				Card defendCard = remainingCards
					.Where(c => c.Suit == attackCard.Suit && (c.Price > attackCard.Price || c.Price == CardPrice.Ace && attackCard.Price == CardPrice.King))
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (defendCard.Equals(default(Card)) && attackCard.Suit != GlobalState.Instance.trumpCard.Suit)
				{
					defendCard = remainingCards
						.Where(c => c.Suit == GlobalState.Instance.trumpCard.Suit)
						.OrderBy(c => c.Price)
						.FirstOrDefault();
				}

				if (defendCard.Equals(default(Card)))
				{
					unsuccessfulDef = true;
					break;
				}

				selectedCards.Add(defendCard);
				remainingCards.Remove(defendCard);
			}

			if (unsuccessfulDef)
			{
				selectedCards.Clear();

				Card transferCard = cards
					.Where(c => c.Price == GlobalState.Instance.attackCards[0].Price)
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (transferCard.Equals(default(Card)))
				{
					StartCoroutine(ExecutePlayCardsRoutine(() => GlobalState.Instance.TakeCards(), Animation.Take));
				}
				else
				{
					selectedCards.Add(transferCard);
					StartCoroutine(ExecutePlayCardsRoutine(() => GlobalState.Instance.PlayCards(selectedCards), Animation.Transfer));
				}
			}
			else
			{
				StartCoroutine(ExecutePlayCardsRoutine(() => GlobalState.Instance.PlayCards(selectedCards), Animation.Play));
			}

			return;
		}

		Dictionary<CardPrice, List<Card>> cardsByPrice = new();
		foreach (Card card in cards)
		{
			if (!cardsByPrice.TryGetValue(card.Price, out var list)) cardsByPrice[card.Price] = new List<Card>();

			cardsByPrice[card.Price].Add(card);
		}

		int randomIndex = UnityEngine.Random.Range(0, cardsByPrice.Values.Count);
		StartCoroutine(ExecutePlayCardsRoutine(() => GlobalState.Instance.PlayCards(cardsByPrice.Values.ElementAt(randomIndex)), Animation.Play));

		return;
	}

	IEnumerator ExecutePlayCardsRoutine(Action gameAction, Animation animation)
	{
		GlobalState.Instance.isAnimating = true;

		// Trigger animation

		yield return _waitForSeconds0_7;

		gameAction.Invoke();

		selectedCards.Clear();

		QuitGame();

		GlobalState.Instance.isAnimating = false;
	}
}
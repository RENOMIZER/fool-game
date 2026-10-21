using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UnityEngine;

public partial class GamblerScript : MonoBehaviour
{
	[NonSerialized] public RangeObservableCollection<Card> cards = new();
	[SerializeField] public Dictionary<Card, GameObject> spawnedCards = new();
	public List<Card> selectedCards = new();
	public GameObject cardPrefab;
	public Transform handPivot;

	public bool isAllowed = false;
	public bool isBot = true;

	public int initialTurn;

	delegate void UpdateBehavior();
	UpdateBehavior updateBehavior;

	static WaitForSeconds _waitForSeconds0_7 = new(0.7f);
	static WaitForSeconds _waitForSeconds0_01 = new(0.01f);

	void Start()
	{
		if (isBot) updateBehavior = BotBehaviour;
		else updateBehavior = PlayerBehaviour;
	}

	void Update()
	{
		if (!isAllowed) return;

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

	public void QuitGame()
	{
		if (cards.Count == 0)
		{
			GlobalState.Instance.GameController.LeaveGame(this);

			Debug.Log($"{gameObject.name} I'm out, players left: {GlobalState.Instance.GameController.gamblerScripts.Count}; cards left: {cards.Count}");

			return;
		}
	}
}
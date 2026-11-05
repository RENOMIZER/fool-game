using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UnityEngine;

public partial class GamblerScript : MonoBehaviour, IGambler
{
	[NonSerialized] private readonly RangeObservableCollection<Card> _cards = new();

	public RangeObservableCollection<Card> Cards => _cards;
	public string Name => gameObject.name;

	[field: SerializeField] public bool IsAllowed { get; set; } = false;
	[field: SerializeField] public bool IsBot { get; set; } = false;

	public GameObject cardPrefab;
	public Transform handPivot;
	public Light spotlight;

	[SerializeField] private Dictionary<Card, GameObject> spawnedCards = new();
	public List<Card> selectedCards = new();

	public int InitialTurn { get; set; }
	public Dictionary<Card, GameObject> SpawnedCards { get => spawnedCards; set => spawnedCards = value; }

	public event Action HandlePlayerSelect;

	delegate void UpdateBehavior();
	UpdateBehavior _updateBehavior;

	void Start()
	{
		_updateBehavior = IsBot ? BotBehaviour : PlayerBehaviour;
	}

	void Update()
	{
		if (!IsAllowed) return;

		_updateBehavior();
	}

	void OnEnable() { _cards.CollectionChanged += OnHandChanged; }
	void OnDisable() { _cards.CollectionChanged -= OnHandChanged; }

	void OnHandChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
			case NotifyCollectionChangedAction.Add:
				if (e.NewItems != null) foreach (Card newCard in e.NewItems) SpawnCard(newCard);
				break;

			case NotifyCollectionChangedAction.Remove:
				RearrangeCards();
				break;

			case NotifyCollectionChangedAction.Reset:
				FlushCards();
				break;
		}
	}

	public void ClearHand()
	{
		_cards.Clear();
	}

	public void LightOff()
	{
		spotlight.enabled = false;
	}

	public void SetLightColor(Color color)
	{
		spotlight.color = color;
		spotlight.intensity = 20;
	}

	public void CheckForExit(GameController gameController)
	{
		if (_cards.Count == 0)
		{
			gameController.LeaveGame(this);
		}
	}
}
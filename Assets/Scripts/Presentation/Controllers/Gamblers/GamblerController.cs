using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UnityEngine;

public partial class GamblerController : MonoBehaviour, IGamblerController
{
	[NonSerialized] private readonly RangeObservableCollection<Card> _cards = new();
	[SerializeField] private readonly Dictionary<Card, GameObject> spawnedCards = new();
	private readonly List<Card> selectedCards = new();

	public RangeObservableCollection<Card> Cards => _cards;
	public Dictionary<Card, GameObject> SpawnedCards => spawnedCards;
	public List<Card> SelectedCards => selectedCards;
	public string Name => gameObject.name;

	[field: SerializeField] public bool IsAllowed { get; set; } = false;
	[field: SerializeField] public bool IsBot { get; private set; } = false;
	[field: SerializeField] public GameObject GameObject { get; private set; }

	[SerializeField] private Transform handPivot;
	public GameObject cardPrefab;
	public Light spotlight;

	public Transform HandPivot => handPivot;

	delegate void UpdateBehavior();
	UpdateBehavior _updateBehavior;

	void Start()
	{
		GameObject = gameObject;
		_updateBehavior = IsBot ? BotBehaviour : PlayerBehaviour;
	}

	void Update()
	{
		if (!IsAllowed) return;

		_updateBehavior();
	}

	void OnEnable() { _cards.CollectionChanged += OnHandChanged; }
	void OnDisable() { _cards.CollectionChanged -= OnHandChanged; }

	public void Init(GameController gameController, AudioController audioController, GamblerStateDto dto = null)
	{
		this.gameController = gameController;
		this.audioController = audioController;

		if (dto == null) return;

		IsAllowed = dto.isAllowed;
		IsBot = dto.isBot;
		gameObject.name = dto.name;

		_cards.InsertRange(0, dto.cards);
		selectedCards.InsertRange(0, dto.selectedCards);
	}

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
				DestroyCards();
				break;
		}
	}

	public void ClearHand()
	{
		_cards.Clear();
		spawnedCards.Clear();
	}

	public void LightOff()
	{
		spotlight.enabled = false;
	}

	public void LightOn()
	{
		spotlight.enabled = true;
		spotlight.color = new Color(1f, 0.9451f, 0.8902f);
		spotlight.intensity = 5;
	}

	public void SetLightColor(Color color, int intensity)
	{
		spotlight.color = color;
		spotlight.intensity = intensity;
	}

	public void CheckForExit(GameController gameController)
	{
		if (_cards.Count == 0)
		{
			gameController.LeaveGame(this);
		}
	}
}
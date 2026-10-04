using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.UIElements;

public class GlobalState : MonoBehaviour
{
  public static GlobalState Instance { get; private set; }
  public DebugUIController DebugUIController { get; private set; }

  [SerializeField] FontDefinition debugFont;
  [SerializeField] public PanelRenderer debugPanelRenderer;

  public int PlayerTurn
  {
    get => _playerTurn;
    set
    {
      _playerTurn = value;
      DebugUIController.UpdateTurn(players[PlayerTurn].name);
    }
  }
  public bool firstTurn = true;
  public int foolPlayer = -1;
  public Card trumpCard;
  public readonly List<PlayerScript> playerScripts = new();
  [NonSerialized] public ObservableCollection<Card> deck;

  int _playerTurn;
  readonly List<GameObject> players = new();
  readonly List<Card> tableCards = new();

  void OnEnable()
  {
    if (Instance != null && Instance != this)
    {
      Destroy(this);
      return;
    }

    DebugUIController = new DebugUIController(debugPanelRenderer, debugFont);

    Instance = this;
  }

  void OnDisable()
  {
    if (deck != null)
    {
      deck.CollectionChanged -= OnDeckChanged;
    }
  }

  void Start()
  {
    InitiateGame();
  }

  public void InitiateGame()
  {
    firstTurn = true;

    deck = DeckUtility.CreateDeck();
    deck.Shuffle();

    deck.CollectionChanged += OnDeckChanged;

    GameObject.FindGameObjectsWithTag("Player", players);

    foreach (GameObject playerObj in players)
    {
      PlayerScript playerScript = playerObj.GetComponent<PlayerScript>();
      playerScripts.Add(playerScript);
      playerScript.cards.Clear();
      playerScript.isThinking = false;
    }

    for (int dealtCards = 7 * players.Count; dealtCards > 0; dealtCards--)
    {
      playerScripts[dealtCards % players.Count].cards.Add(deck[0]);
      deck.RemoveAt(0);
    }

    trumpCard = deck[0];
    DebugUIController.UpdateTrump($"{deck[0].Price} of {deck[0].Suit}s");
    deck.RemoveAt(0);

    PlayerTurn = foolPlayer == -1 ? UnityEngine.Random.Range(0, players.Count) : foolPlayer + 1;
  }

  public void PlayCard(Card card)
  {
    tableCards.Add(card);
    firstTurn = false;
    PlayerTurn = (PlayerTurn + 1) % players.Count;
  }

  void OnDeckChanged(object sender, NotifyCollectionChangedEventArgs e)
  {
    if (sender is ObservableCollection<Card> deck)
    {
      DebugUIController.UpdateDeck(deck);
    }
  }
}
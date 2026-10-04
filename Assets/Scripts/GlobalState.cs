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


  int _playerTurn;
  public int PlayerTurn
  {
    get => _playerTurn;
    set
    {
      _playerTurn = value;
      DebugUIController.UpdateTurn(players[PlayerTurn].name);
    }
  }

  [NonSerialized]
  public ObservableCollection<Card> attackCards = new();
  [NonSerialized]
  public ObservableCollection<Card> defendCards = new();
  [NonSerialized]
  public ObservableCollection<Card> deck = new();
  [SerializeField]
  public PanelRenderer debugPanelRenderer;
  public Card trumpCard;
  public List<PlayerScript> playerScripts;
  public bool firstTurn = true;
  public int foolPlayer = -1;

  [SerializeField]
  FontDefinition debugFont;
  readonly List<GameObject> players = new();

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
    deck.CollectionChanged -= OnDeckChanged;
    attackCards.CollectionChanged -= OnAttackChanged;
    defendCards.CollectionChanged -= OnDefendChanged;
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

    attackCards.Clear();
    defendCards.Clear();

    deck.CollectionChanged += OnDeckChanged;
    attackCards.CollectionChanged += OnAttackChanged;
    defendCards.CollectionChanged += OnDefendChanged;

    GameObject.FindGameObjectsWithTag("Player", players);

    players.Sort((p1, p2) => Comparer<string>.Default.Compare(p1.name, p2.name));

    foreach (GameObject playerObj in players)
    {
      PlayerScript playerScript = playerObj.GetComponent<PlayerScript>();
      playerScripts.Add(playerScript);
      playerScript.cards.Clear();
      playerScript.isThinking = false;
    }

    for (int dealtCards = 6 * players.Count; dealtCards > 0; dealtCards--)
    {
      playerScripts[dealtCards % players.Count].cards.Add(deck[0]);
      deck.RemoveAt(0);
    }

    trumpCard = deck[0];
    DebugUIController.UpdateTrump($"{deck[0].Price} of {deck[0].Suit}s");
    deck.RemoveAt(0);

    PlayerTurn = foolPlayer == -1 ? UnityEngine.Random.Range(0, players.Count) : foolPlayer + 1;
  }

  public void PlayFirstCard(List<Card> cards)
  {
    foreach (Card card in cards)
    {
      attackCards.Add(card);
    }

    firstTurn = false;

    PlayerTurn = (PlayerTurn + 1) % players.Count;
  }

  public void PlayDefendCard(Card card)
  {
    defendCards.Add(card);
  }

  public void PlayAttackCard(List<Card> cards)
  {
    foreach (Card card in cards)
    {
      attackCards.Add(card);
    }

    PlayerTurn = (PlayerTurn + 1) % players.Count;
  }

  public List<Card> TakeCards()
  {
    List<Card> cards = new();

    cards.AddRange(attackCards);
    cards.AddRange(defendCards);

    attackCards.Clear();
    defendCards.Clear();

    PlayerTurn = (PlayerTurn + 1) % players.Count;

    ServeCards();

    return cards;
  }

  public void BeatCards()
  {
    attackCards.Clear();
    defendCards.Clear();

    PlayerTurn = (PlayerTurn + 1) % players.Count;

    ServeCards();
  }

  public void ServeCards()
  {
    while (playerScripts[PlayerTurn].cards.Count < 6 && deck.Count > 0)
    {
      Debug.Log($"{players[PlayerTurn].name} refill {deck[0].Price} of {deck[0].Suit}s");
      playerScripts[PlayerTurn].cards.Add(deck[0]);
      deck.RemoveAt(0);
    }

    for (int i = 0; i < players.Count - 2; i++)
    {
      PlayerScript player = playerScripts[(PlayerTurn + 2 + i) % players.Count];

      while (player.cards.Count < 6 && deck.Count > 0)
      {
        Debug.Log($"{players[(PlayerTurn + 2 + i) % players.Count].name} refill {deck[0].Price} of {deck[0].Suit}s");
        player.cards.Add(deck[0]);
        deck.RemoveAt(0);
      }
    }

    while (playerScripts[(PlayerTurn + 1) % players.Count].cards.Count < 6 && deck.Count > 0)
    {
      Debug.Log($"{players[(PlayerTurn + 1) % players.Count].name} refill {deck[0].Price} of {deck[0].Suit}s");
      playerScripts[(PlayerTurn + 1) % players.Count].cards.Add(deck[0]);
      deck.RemoveAt(0);
    }
  }

  public void LeaveGame(int playerId)
  {
    players.RemoveAt(playerId);
    playerScripts.RemoveAt(playerId);

    PlayerTurn %= players.Count;
  }

  public void EndGame()
  {
    players.Clear();
    playerScripts.Clear();

    foolPlayer = PlayerTurn;
  }

  void OnDeckChanged(object sender, NotifyCollectionChangedEventArgs e)
  {
    if (sender is ObservableCollection<Card> deck)
    {
      DebugUIController.UpdateDeck(deck);
    }
  }

  void OnAttackChanged(object sender, NotifyCollectionChangedEventArgs e)
  {
    if (sender is ObservableCollection<Card> attack)
    {
      DebugUIController.UpdateAttack(attack);
    }
  }

  void OnDefendChanged(object sender, NotifyCollectionChangedEventArgs e)
  {
    if (sender is ObservableCollection<Card> defend)
    {
      DebugUIController.UpdateDefend(defend);
    }
  }
}
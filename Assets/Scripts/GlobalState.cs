using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GlobalState : MonoBehaviour
{
  public static GlobalState Instance { get; private set; }

  [SerializeField] private FontDefinition debugFont;
  [SerializeField] private PanelRenderer debugPanelRenderer;

  public DebugUIController DebugUIController { get; private set; }

  public int playerTurn;
  public int foolPlayer = -1;
  public Card trumpCard;
  public List<Card> deck;

  private readonly List<GameObject> players = new();
  private readonly List<PlayerScript> playerScripts = new();

  private void Awake()
  {
    if (Instance != null && Instance != this)
    {
      Destroy(this);
      return;
    }

    DebugUIController = new DebugUIController(debugPanelRenderer, debugFont);

    Instance = this;
  }
  private void Start()
  {
    InitiateGame();
  }

  public void InitiateGame()
  {
    deck = DeckUtility.CreateDeck();
    deck.Shuffle();

    GameObject.FindGameObjectsWithTag("Player", players);

    foreach (GameObject playerObj in players)
    {
      PlayerScript playerScript = playerObj.GetComponent<PlayerScript>();
      playerScripts.Add(playerScript);
    }

    for (int dealtCards = 7 * players.Count; dealtCards > 0; dealtCards--)
    {
      playerScripts[dealtCards % players.Count].cards.Add(deck[0]);
      deck.RemoveAt(0);
    }

    // foreach (PlayerScript player in playerScripts)
    // {
    //   Debug.Log("This player's cards:");
    //   foreach (Card card in player.cards)
    //   {
    //     Debug.Log($"{card.Price} of {card.Suit}s");
    //   }
    // }

    trumpCard = deck[0];
    DebugUIController.UpdateTrump($"{deck[0].Price} of {deck[0].Suit}s");
    deck.RemoveAt(0);

    DebugUIController.UpdateDeck(deck);

    playerTurn = foolPlayer == -1 ? Random.Range(0, players.Count) : foolPlayer + 1;
    DebugUIController.UpdateTurn(players[playerTurn].name);
  }
}
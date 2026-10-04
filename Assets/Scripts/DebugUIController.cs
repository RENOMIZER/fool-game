using System.Collections.ObjectModel;
using UnityEngine;
using UnityEngine.UIElements;

public class DebugUIController
{
  Label turnValLabel;
  Label trumpValLabel;
  GroupBox deckBox;
  GroupBox attackBox;
  GroupBox defendBox;
  Button newGameButton;
  FontDefinition debugFont;

  public DebugUIController(PanelRenderer panelRenderer, FontDefinition _debugFont)
  {
    panelRenderer?.RegisterUIReloadCallback(OnUIReload);
    debugFont = _debugFont;
  }

  void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
  {
    if (root == null) return;

    turnValLabel = root.Q<Label>("turnVal");
    trumpValLabel = root.Q<Label>("trumpVal");
    newGameButton = root.Q<Button>("newGame");
    deckBox = root.Q<GroupBox>("deckBox");
    attackBox = root.Q<GroupBox>("attackBox");
    defendBox = root.Q<GroupBox>("defendBox");

    if (newGameButton != null)
    {
      newGameButton.clicked -= OnNewGameClicked;
      newGameButton.clicked += OnNewGameClicked;
    }
  }

  void OnNewGameClicked()
  {
    GlobalState.Instance.InitiateGame();
    Debug.Log("New game started");
  }

  public void UpdateTurn(string turn)
  {
    if (turnValLabel == null) return;

    turnValLabel.text = turn;
  }

  public void UpdateTrump(string trumpName)
  {
    if (trumpValLabel == null) return;

    trumpValLabel.text = trumpName;
  }

  public void UpdateDeck(ObservableCollection<Card> deck)
  {
    if (deckBox == null) return;

    deckBox.Clear();

    foreach (Card card in deck)
    {
      Label cardLabel = new($"{card.Price} of {card.Suit}s");
      cardLabel.style.unityFontDefinition = debugFont;
      cardLabel.style.marginBottom = 0;
      cardLabel.style.marginTop = 0;
      cardLabel.style.paddingBottom = 0;
      cardLabel.style.paddingTop = 0;

      deckBox.Add(cardLabel);
    }
  }

  public void UpdateAttack(ObservableCollection<Card> attack)
  {
    if (attackBox == null) return;

    attackBox.Clear();

    foreach (Card card in attack)
    {
      Label cardLabel = new($"{card.Price} of {card.Suit}s");
      cardLabel.style.unityFontDefinition = debugFont;

      attackBox.Add(cardLabel);
    }
  }

  public void UpdateDefend(ObservableCollection<Card> defend)
  {
    if (defendBox == null) return;

    defendBox.Clear();

    foreach (Card card in defend)
    {
      Label cardLabel = new($"{card.Price} of {card.Suit}s");
      cardLabel.style.unityFontDefinition = debugFont;

      defendBox.Add(cardLabel);
    }
  }
}
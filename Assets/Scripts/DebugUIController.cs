using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;
using UnityEngine.UIElements;

public class DebugUIController
{
	Label turnValLabel;
	Label trumpValLabel;
	Label lastValLabel;
	Label leftValLabel;
	GroupBox deckBox;
	GroupBox attackBox;
	GroupBox playerBox;
	Button newGameButton;
	FontDefinition debugFont;

	int lastCount = 0;

	public DebugUIController(PanelRenderer panelRenderer, FontDefinition _debugFont)
	{
		if (panelRenderer != null) panelRenderer.RegisterUIReloadCallback(OnUIReload);
		debugFont = _debugFont;
	}

	void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
	{
		if (root == null) return;

		turnValLabel = root.Q<Label>("turnVal");
		trumpValLabel = root.Q<Label>("trumpVal");
		lastValLabel = root.Q<Label>("lastVal");
		leftValLabel = root.Q<Label>("leftVal");
		newGameButton = root.Q<Button>("newGame");
		deckBox = root.Q<GroupBox>("deckBox");
		attackBox = root.Q<GroupBox>("attackBox");
		playerBox = root.Q<GroupBox>("playerBox");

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

	public void UpdateLeft(int left)
	{
		if (leftValLabel == null) return;

		leftValLabel.text = left.ToString();
	}

	public void UpdateLast(Fail last)
	{
		if (lastValLabel == null) return;

		if (lastValLabel.text == (lastCount == 0 ? last.ToString() : $"{last} ({lastCount})")) lastCount++;
		else lastCount = 0;

		lastValLabel.text = lastCount == 0 ? last.ToString() : $"{last} ({lastCount})";
	}

	public void UpdateTurn(string name, int turn)
	{
		if (turnValLabel == null) return;

		turnValLabel.text = $"{name} ({turn})";
	}

	public void UpdateTrump(string trumpName)
	{
		if (trumpValLabel == null) return;

		trumpValLabel.text = trumpName;
	}

	public void UpdateDeck(RangeObservableCollection<Card> deck)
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

	public void UpdateAttack(RangeObservableCollection<Card> attack)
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

	public void UpdatePlayer(List<Card> player)
	{
		if (playerBox == null) return;

		playerBox.Clear();

		foreach (Card card in player)
		{
			Label cardLabel = new($"{card.Price} of {card.Suit}s");
			cardLabel.style.unityFontDefinition = debugFont;

			playerBox.Add(cardLabel);
		}
	}
}
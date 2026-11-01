using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class DebugUIController : MonoBehaviour
{
	[SerializeField] private StyleFont debugFont;

	public event Action OnNewGameRequested;

	private Label turnValLabel;
	private Label trumpValLabel;
	private Label lastValLabel;
	private Label leftValLabel;
	private GroupBox deckBox;
	private GroupBox attackBox;
	private GroupBox playerBox;
	private Button newGameButton;

	private int lastCount = 0;

	void Awake()
	{
		GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
	}

	public void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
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

	public void OnNewGameClicked()
	{
		OnNewGameRequested.Invoke();
		Debug.Log("New game requested from UI");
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

	public void UpdateDeck(List<Card> deck)
	{
		if (deckBox == null) return;

		deckBox.Clear();

		foreach (Card card in deck)
		{
			Label cardLabel = new($"{card.Price} of {card.Suit}s");
			cardLabel.style.unityFont = debugFont;
			cardLabel.style.marginBottom = 0;
			cardLabel.style.marginTop = 0;
			cardLabel.style.paddingBottom = 0;
			cardLabel.style.paddingTop = 0;

			deckBox.Add(cardLabel);
		}
	}

	public void UpdateAttack(List<Card> attack)
	{
		if (attackBox == null) return;

		attackBox.Clear();

		foreach (Card card in attack)
		{
			Label cardLabel = new($"{card.Price} of {card.Suit}s");
			cardLabel.style.unityFont = debugFont;

			attackBox.Add(cardLabel);
		}
	}

	public void ClearAttack()
	{
		if (attackBox == null) return;

		attackBox.Clear();
	}

	public void UpdatePlayer(List<Card> player)
	{
		if (playerBox == null) return;

		playerBox.Clear();

		foreach (Card card in player)
		{
			Label cardLabel = new($"{card.Price} of {card.Suit}s");
			cardLabel.style.unityFont = debugFont;

			playerBox.Add(cardLabel);
		}
	}
}
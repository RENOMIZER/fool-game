using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public partial class GlobalState : MonoBehaviour
{
	public static GlobalState Instance { get; private set; }


	public DebugUIController DebugUIController { get; private set; }
	public UIController UIController { get; private set; }
	public GameController GameController { get; private set; }

	public bool isChooseCards = false;
	public bool isGameReady = false;
	public bool isAttacking = false;
	public bool isTransfer = false;

	public PlayerAnimation playerAnimation = PlayerAnimation.None;

	[NonSerialized] public int? foolPlayer = null;
	[NonSerialized] public int? humanPlayer = null;
	public int playerTurn;
	public Card trumpCard;

	void OnEnable()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(this);
			return;
		}

		PanelRenderer debugUIPanelRenderer = GameObject.FindGameObjectWithTag("DebugUI").GetComponent<PanelRenderer>();
		Font debugUIFont = Resources.Load<Font>("Fonts/NotoSerif");
		DebugUIController = new(debugUIPanelRenderer, debugUIFont);

		PanelRenderer UIPanelRenderer = GameObject.FindGameObjectWithTag("UI").GetComponent<PanelRenderer>();
		UIController = new(UIPanelRenderer);

		GameController = new();

		Instance = this;
	}

	void Start()
	{
		GameController.InitiateGame();
		GameController.StartGame();
	}
}
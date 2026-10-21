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
	public AnimationOrchestrator AnimationOrchestrator { get; private set; }

	public bool isChooseCards = false;
	public bool isGameReady = false;
	public bool isAttacking = false;
	public bool isTransfer = false;

	[NonSerialized] public int? foolPlayer = null;
	[NonSerialized] public int? humanPlayer = null;
	public int playerTurn;
	public Card trumpCard;

	void OnEnable()
	{
		/*
			Singleton logic
		**/
		if (Instance != null && Instance != this)
		{
			Destroy(this);
			return;
		}

		Instance = this;

		/*
			Initialize debug UI controller
		**/
		PanelRenderer debugUIPanelRenderer = GameObject.FindGameObjectWithTag("DebugUI").GetComponent<PanelRenderer>();
		Font debugUIFont = Resources.Load<Font>("Fonts/NotoSerif");
		DebugUIController = new(debugUIPanelRenderer, debugUIFont);

		/*
			Initialize UI controller
		**/
		PanelRenderer UIPanelRenderer = GameObject.FindGameObjectWithTag("UI").GetComponent<PanelRenderer>();
		UIController = new(UIPanelRenderer);

		/*
			Initialize game controller
		**/
		GameController = new();

		/*
			Find animation orchestrator
		**/
		AnimationOrchestrator = GameObject.FindGameObjectWithTag("AnimationOrchestrator").GetComponent<AnimationOrchestrator>();
	}

	void Start()
	{
		GameController.InitiateGame();
		GameController.StartGame();
	}

	void Update()
	{
		if (!isGameReady || GameController.gamblerScripts.Count == 0) return;

		if (!AnimationOrchestrator.isAnimationPlaying && !GameController.gamblerScripts[playerTurn].isAllowed)
		{
			GameController.gamblerScripts[playerTurn].isAllowed = true;
		}
	}
}
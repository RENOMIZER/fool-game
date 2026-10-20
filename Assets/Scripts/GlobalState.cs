using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public partial class GlobalState : MonoBehaviour
{
	public static GlobalState Instance { get; private set; }
	static readonly WaitUntil _waitUntilGlobalAnimation = new(() => Instance.currentAnimation == GlobalAnimation.None);


	public DebugUIController DebugUIController { get; private set; }
	public UIController UIController { get; private set; }

	public readonly List<Card> tableCards = new();
	public readonly List<GamblerScript> gamblerScripts = new();

	public bool isChooseCards = false;
	public bool isGameReady = false;
	public bool isAttacking = false;
	public bool isTransfer = false;

	public PlayerAnimation playerAnimation = PlayerAnimation.None;
	public GlobalAnimation currentAnimation = GlobalAnimation.None;

	[NonSerialized] public int? foolPlayer = null;
	[NonSerialized] public int? humanPlayer = null;
	public int playerTurn;

	public Card trumpCard;
	public PanelRenderer debugPanelRenderer;
	public PanelRenderer uiPanelRenderer;

	StyleFont debugFont;
	List<Card> deck = new();

	void OnEnable()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(this);
			return;
		}

		DebugUIController = new DebugUIController(debugPanelRenderer, debugFont);
		UIController = new UIController(uiPanelRenderer);

		Instance = this;
	}

	void Awake()
	{
		debugFont = Resources.Load<Font>("Fonts/NotoSerif");
	}

	void Start()
	{
		InitiateGame();
	}
}
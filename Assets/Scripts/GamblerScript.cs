using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class GamblerScript : MonoBehaviour
{
	[NonSerialized] public RangeObservableCollection<Card> cards = new();
	[SerializeField] public Dictionary<Card, GameObject> spawnedCards = new();
	public List<Card> selectedCards = new();
	public GameObject cardPrefab;
	public GameObject cameraRoot;
	public Transform handPivot;

	public bool isBot;
	public int initialTurn;
	public int currentTurn;

	delegate void UpdateBehavior();
	UpdateBehavior updateBehavior;

	static WaitForSeconds _waitForSeconds0_7 = new(0.7f);
	static Vector3 defaultCameraRotation = new(36.512f, 0, 0);
	static Vector2 screenDimensions;
	static readonly float smoothSpeed = 10f;

	static InputAction viewAround;

	void Awake()
	{
		if (isBot) updateBehavior = BotBehaviour;
		else
		{
			updateBehavior = PlayerBehaviour;
			viewAround = InputSystem.actions.FindAction("view");
			screenDimensions = new(Screen.width, Screen.height);
		}
	}

	void Update()
	{
		if (!isBot) PlayerLookArround();

		if (GlobalState.Instance.gamblerScripts.Count == 0 || !GlobalState.Instance.isGameReady || GlobalState.Instance.playerAnimation != PlayerAnimation.None) return;

		if (GlobalState.Instance.gamblerScripts[GlobalState.Instance.playerTurn] != this) return;

		if (GlobalState.Instance.gamblerScripts.Count == 1)
		{
			Debug.Log($"{gameObject.name} I'm a fool, players left: {GlobalState.Instance.gamblerScripts.Count}; cards left: {cards.Count}");
			GlobalState.Instance.EndGame();
			enabled = false;
			return;
		}

		if (isBot) Debug.Log($"{gameObject.name} my turn, players left: {GlobalState.Instance.gamblerScripts.Count}; cards left: {cards.Count}");

		currentTurn = GlobalState.Instance.playerTurn;

		updateBehavior();
	}

	void OnEnable() { cards.CollectionChanged += OnHandChanged; }

	void OnDisable() { cards.CollectionChanged -= OnHandChanged; }

	void OnHandChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
			case NotifyCollectionChangedAction.Add:
				foreach (Card newCard in e.NewItems) SpawnCard(newCard);
				break;

			case NotifyCollectionChangedAction.Remove:
				foreach (Card removedCard in e.OldItems) DeleteCard(removedCard);
				break;

			case NotifyCollectionChangedAction.Reset:
				FlushCards();
				break;
		}
	}

	public void QuitGame()
	{
		if (cards.Count == 0)
		{
			GlobalState.Instance.LeaveGame(currentTurn);

			enabled = false;

			Debug.Log($"{gameObject.name} I'm out, players left: {GlobalState.Instance.gamblerScripts.Count}; cards left: {cards.Count}");

			return;
		}
	}

	void PlayerLookArround()
	{
		Quaternion targetRotation;

		if (viewAround.IsPressed())
		{

			Vector2 normalizedMouse = (Mouse.current.position.ReadValue() - screenDimensions / 2) / screenDimensions * 2;
			normalizedMouse.x = Mathf.Clamp(normalizedMouse.x, -1, 1);
			normalizedMouse.y = Mathf.Clamp(normalizedMouse.y, -1, 1) * -1;

			targetRotation = Quaternion.Euler(
				defaultCameraRotation.x + normalizedMouse.y * (normalizedMouse.y > 0 ? 30 : 50),
				defaultCameraRotation.y + normalizedMouse.x * 50, 0);

			Debug.Log($"X: {Mouse.current.position.ReadValue().x}, Y: {Mouse.current.position.ReadValue().y}");
			Debug.Log($"X: {normalizedMouse.x}, Y: {normalizedMouse.y}");
		}
		else
		{
			targetRotation = Quaternion.Euler(defaultCameraRotation);
		}

		cameraRoot.transform.rotation = Quaternion.Slerp(cameraRoot.transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);
	}

	IEnumerator ExecutePlayCardsRoutine(Action gameAction, PlayerAnimation animation)
	{
		GlobalState.Instance.playerAnimation = animation;

		// Trigger animation

		yield return _waitForSeconds0_7;

		gameAction.Invoke();

		selectedCards.Clear();

		QuitGame();

		GlobalState.Instance.playerAnimation = PlayerAnimation.None;
	}
}
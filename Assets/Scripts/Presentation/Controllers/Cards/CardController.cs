using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CardController : MonoBehaviour
{
	private static readonly int IsSelectedHash = Animator.StringToHash("isSelected");
	private static InputAction leftClick;
	private static InputAction rightClick;
	private MouseEventForwarder cardCollider;

	private IGamblerController playerScript;
	private AudioController audioController;
	private Card card;

	private bool isMouseOver = false;
	private bool isSelected = false;
	private Animator animator;

	void OnDisable()
	{
		if (playerScript.IsBot) return;

		leftClick.performed -= OnLeftClick;
		rightClick.performed -= OnRightClick;

		cardCollider.MouseOver -= HandleChildMouseOver;
		cardCollider.MouseExit -= HandleChildMouseExit;
	}

	public void Init(IGamblerController playerScript, Card card, AudioController audioController)
	{
		this.card = card;
		this.playerScript = playerScript;
		this.audioController = audioController;

		if (playerScript.IsBot) return;

		leftClick = InputSystem.actions.FindAction("Play");
		rightClick = InputSystem.actions.FindAction("Select");

		cardCollider = GetComponentInChildren<MouseEventForwarder>();

		leftClick.performed += OnLeftClick;
		rightClick.performed += OnRightClick;

		cardCollider.MouseOver += HandleChildMouseOver;
		cardCollider.MouseExit += HandleChildMouseExit;

		animator = GetComponentInChildren<Animator>();
	}

	public void ResetCardState()
	{
		if (isSelected && !isMouseOver) animator?.SetBool(IsSelectedHash, false);

		isSelected = false;
	}

	public void HandleChildMouseOver()
	{
		isMouseOver = true;

		if (playerScript.IsAllowed)
			if (!isSelected) animator?.SetBool(IsSelectedHash, true);
	}

	public void HandleChildMouseExit()
	{
		isMouseOver = false;

		if (playerScript.IsAllowed)
			if (!isSelected) animator?.SetBool(IsSelectedHash, false);
	}

	void OnLeftClick(InputAction.CallbackContext context)
	{
		if (IsPointerOverUI()) return;

		if (!playerScript.IsAllowed || !isMouseOver) return;

		playerScript.OnHumanCardPlayed(card, isSelected);
	}

	void OnRightClick(InputAction.CallbackContext context)
	{
		if (!playerScript.IsAllowed || !isMouseOver) return;

		audioController.PlayCardSelect();

		ToggleSelection();
	}

	private void ToggleSelection()
	{
		if (!isSelected)
		{
			isSelected = true;
			playerScript.SelectedCards.Add(card);
		}
		else
		{
			isSelected = false;
			playerScript.SelectedCards.Remove(card);
		}
	}

	private bool IsPointerOverUI()
	{
		if (EventSystem.current == null) return false;

		PointerEventData eventData = new(EventSystem.current)
		{
			position = Mouse.current.position.ReadValue()
		};

		List<RaycastResult> results = new();
		EventSystem.current.RaycastAll(eventData, results);

		return results.Count > 0;
	}
}

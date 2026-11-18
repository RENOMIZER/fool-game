using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CardScript : MonoBehaviour
{
	private static readonly int IsSelectedHash = Animator.StringToHash("isSelected");
	public GamblerScript playerScript;
	public Card card;

	bool isMouseOver = false;
	bool isSelected = false;
	Animator animator;

	static InputAction leftClick;
	static InputAction rightClick;

	void OnEnable()
	{
		if (playerScript == null || playerScript.IsBot) return;

		MouseEventForwarder cardCollider;

		leftClick = InputSystem.actions.FindAction("Play");
		rightClick = InputSystem.actions.FindAction("Select");

		cardCollider = GetComponentInChildren<MouseEventForwarder>();

		leftClick.performed += OnLeftClick;
		rightClick.performed += OnRightClick;

		cardCollider.MouseOver += HandleChildMouseOver;
		cardCollider.MouseExit += HandleChildMouseExit;

		animator = GetComponentInChildren<Animator>();
	}
	void OnDisable()
	{
		if (playerScript == null || playerScript.IsBot) return;

		leftClick.performed -= OnLeftClick;
		rightClick.performed -= OnRightClick;

		MouseEventForwarder cardCollider = GetComponentInChildren<MouseEventForwarder>();

		cardCollider.MouseOver -= HandleChildMouseOver;
		cardCollider.MouseExit -= HandleChildMouseExit;
	}

	public void ResetCardState()
	{
		if (isSelected && !isMouseOver && animator != null) animator.SetBool(IsSelectedHash, false);

		isSelected = false;
	}

	public void HandleChildMouseOver()
	{
		isMouseOver = true;

		if (animator != null && playerScript != null && playerScript.IsAllowed)
			if (!isSelected) animator.SetBool(IsSelectedHash, true);
	}

	public void HandleChildMouseExit()
	{
		isMouseOver = false;

		if (animator != null && playerScript != null && playerScript.IsAllowed)
			if (!isSelected) animator.SetBool(IsSelectedHash, false);
	}

	void OnLeftClick(InputAction.CallbackContext context)
	{
		if (IsPointerOverUI() || playerScript == null) return;

		if (!playerScript.IsAllowed || !isMouseOver) return;

		playerScript.OnHumanCardClicked(card, isSelected);
	}

	void OnRightClick(InputAction.CallbackContext context)
	{
		if (playerScript == null || !playerScript.IsAllowed || !isMouseOver) return;

		playerScript.OnHumanCardSelected();

		ToggleSelection();
	}

	private void ToggleSelection()
	{
		if (!isSelected)
		{
			isSelected = true;
			playerScript.selectedCards.Add(card);
		}
		else
		{
			isSelected = false;
			playerScript.selectedCards.Remove(card);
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

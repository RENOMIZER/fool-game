using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CardScript : MonoBehaviour
{
	public GamblerScript playerScript;
	public Card card;

	bool isMouseOver = false;
	bool isSelected = false;

	InputAction leftClick;
	InputAction rightClick;

	void OnEnable()
	{
		leftClick = InputSystem.actions.FindAction("Play");
		rightClick = InputSystem.actions.FindAction("Select");

		leftClick.performed += OnLeftClick;
		rightClick.performed += OnRightClick;
	}
	void OnDisable()
	{
		leftClick.performed -= OnLeftClick;
		rightClick.performed -= OnRightClick;
	}

	void Update()
	{
		if (!GlobalState.Instance.isChooseCards || !isMouseOver) return;
	}

	void Reset()
	{
		// if (isSelected && !isMouseOver) transform.Translate(new Vector3(0, 0, -0.15f), Space.Self);

		isSelected = false;
	}

	public void OnChildMouseOver() { }

	public void OnChildMouseEnter()
	{
		isMouseOver = true;

		// if (!isSelected && GlobalState.Instance.isChooseCards) transform.Translate(new Vector3(0, 0, 0.15f), Space.Self);
	}

	public void OnChildMouseExit()
	{
		isMouseOver = false;

		// if (!isSelected && GlobalState.Instance.isChooseCards) transform.Translate(new Vector3(0, 0, -0.15f), Space.Self);
	}

	void OnLeftClick(InputAction.CallbackContext context)
	{
		if (IsPointerOverUI()) return;

		if (!GlobalState.Instance.isChooseCards || !isMouseOver) return;

		if (!isSelected) playerScript.selectedCards.Add(card);

		Fail fail = GlobalState.Instance.PlayCards(playerScript.selectedCards);
		GlobalState.Instance.DebugUIController.UpdateLast(fail);

		if (fail != Fail.None)
		{
			foreach (var script in playerScript.gameObject.GetComponentsInChildren<CardScript>()) script.Reset();
		}
		else GlobalState.Instance.isChooseCards = false;

		playerScript.selectedCards.Clear();
		GlobalState.Instance.DebugUIController.UpdatePlayer(playerScript.selectedCards);

		playerScript.QuitGame();
	}

	void OnRightClick(InputAction.CallbackContext context)
	{
		if (!GlobalState.Instance.isChooseCards || !isMouseOver) return;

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

		GlobalState.Instance.DebugUIController.UpdatePlayer(playerScript.selectedCards);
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

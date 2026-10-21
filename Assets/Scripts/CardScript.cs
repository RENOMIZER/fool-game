using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CardScript : MonoBehaviour
{
	private static readonly int IsSelectedHash = Animator.StringToHash("isSelected");
	public GamblerScript playerScript;
	public Card card;
	public Quaternion targetLocalRotation;
	public Vector3 targetLocalPosition;

	bool isMouseOver = false;
	bool isSelected = false;
	Animator animator;

	static InputAction leftClick;
	static InputAction rightClick;
	static readonly float moveSpeed = 15f;

	void OnEnable()
	{
		if (playerScript == null) return;

		leftClick = InputSystem.actions.FindAction("Play");
		rightClick = InputSystem.actions.FindAction("Select");

		leftClick.performed += OnLeftClick;
		rightClick.performed += OnRightClick;

		animator = GetComponentInChildren<Animator>();
	}
	void OnDisable()
	{
		if (playerScript == null) return;

		leftClick.performed -= OnLeftClick;
		rightClick.performed -= OnRightClick;
	}

	void Update()
	{
		transform.SetLocalPositionAndRotation(
			Vector3.Lerp(transform.localPosition, targetLocalPosition, moveSpeed * Time.deltaTime),
			Quaternion.Slerp(transform.localRotation, targetLocalRotation, moveSpeed * Time.deltaTime)
		);

		if (!GlobalState.Instance.isChooseCards || !isMouseOver || playerScript == null) return;
	}

	void Reset()
	{
		if (isSelected && !isMouseOver) animator.SetBool(IsSelectedHash, false);

		isSelected = false;
	}

	public void OnChildMouseOver() { }

	public void OnChildMouseEnter()
	{
		isMouseOver = true;

		if (animator != null)
			if (!isSelected && GlobalState.Instance.isChooseCards) animator.SetBool(IsSelectedHash, true);
	}

	public void OnChildMouseExit()
	{
		isMouseOver = false;

		if (animator != null)
			if (!isSelected && GlobalState.Instance.isChooseCards) animator.SetBool(IsSelectedHash, false);
	}

	void OnLeftClick(InputAction.CallbackContext context)
	{
		if (IsPointerOverUI()) return;

		if (!GlobalState.Instance.isChooseCards || !isMouseOver) return;

		if (!isSelected) playerScript.selectedCards.Add(card);

		Fail fail = GlobalState.Instance.GameController.PlayCards(playerScript.selectedCards);
		GlobalState.Instance.DebugUIController.UpdateLast(fail);

		Debug.Log(fail);

		if (fail != Fail.None)
		{
			Debug.Log("reseting");
			foreach (var cardObject in playerScript.spawnedCards.Values) cardObject.GetComponent<CardScript>().Reset();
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

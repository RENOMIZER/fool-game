using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CardScript : MonoBehaviour
{
	public PlayerScript playerScript;
	public Card card;

	bool isMouseOver = false;
	bool isSelected = false;
	InputAction leftClick;
	InputAction rightClick;

	void Start()
	{
		leftClick = InputSystem.actions.FindAction("Play");
		rightClick = InputSystem.actions.FindAction("Select");

		leftClick.performed += context =>
		{
			if (!GlobalState.Instance.isChooseCards || !isMouseOver) return;

			if (isSelected)
			{
				Debug.Log("Playing bunch of cards");
			}
			else if (!isSelected && playerScript.selectedCards.Count != 0)
			{
				Debug.Log($"Playing bunch of cards + {card.Price} of {card.Suit}s");
			}
			else if (playerScript.selectedCards.Count == 0)
			{
				Debug.Log($"Playing {card.Price} of {card.Suit}s");
			}
		};

		rightClick.performed += context =>
		{
			if (!GlobalState.Instance.isChooseCards || !isMouseOver) return;

			if (!isSelected)
			{
				isSelected = true;
				playerScript.selectedCards.Add(card);

				Debug.Log($"Added {card.Price} of {card.Suit}s");
			}
			else
			{
				isSelected = false;
				playerScript.selectedCards.Remove(card);

				Debug.Log($"Removed {card.Price} of {card.Suit}s");
			}
		};
	}

	void Update()
	{
		if (!GlobalState.Instance.isChooseCards || !isMouseOver) return;
	}

	public void OnChildMouseOver() { }

	public void OnChildMouseEnter()
	{
		isMouseOver = true;

		if (!isSelected) transform.Translate(new Vector3(0, 0, 0.15f), Space.Self);
	}

	public void OnChildMouseExit()
	{
		isMouseOver = false;

		if (!isSelected) transform.Translate(new Vector3(0, 0, -0.15f), Space.Self);
	}
}

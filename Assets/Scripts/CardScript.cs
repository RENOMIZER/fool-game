using UnityEngine;
using UnityEngine.InputSystem;

public class CardScript : MonoBehaviour
{
	bool isMouseOver = false;
	InputAction leftClick;
	InputAction rightClick;

	void Start()
	{
		leftClick = InputSystem.actions.FindAction("Click");
		rightClick = InputSystem.actions.FindAction("RightClick");

		leftClick.performed += context =>
		{
			if (!GlobalState.Instance.chooseCards || !isMouseOver || leftClick.IsPressed()) return;

			Debug.Log($"{name}, left");
		};

		rightClick.performed += context =>
		{
			if (!GlobalState.Instance.chooseCards || !isMouseOver || rightClick.IsPressed()) return;

			Debug.Log($"{name}, right");
		};
	}

	void Update()
	{
		if (!GlobalState.Instance.chooseCards || !isMouseOver) return;
	}

	public void OnChildMouseOver() { }

	public void OnChildMouseEnter()
	{
		isMouseOver = true;

		transform.Translate(new Vector3(0, 0, 0.15f), Space.Self);
	}

	public void OnChildMouseExit()
	{
		isMouseOver = false;

		transform.Translate(new Vector3(0, 0, -0.15f), Space.Self);
	}
}

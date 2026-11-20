using System;
using UnityEngine;

public class MouseEventForwarder : MonoBehaviour
{
	public event Action MouseOver;
	public event Action MouseEnter;
	public event Action MouseExit;

	private void OnMouseOver()
	{
		MouseOver?.Invoke();
	}

	private void OnMouseEnter()
	{
		MouseEnter?.Invoke();
	}

	private void OnMouseExit()
	{
		MouseExit?.Invoke();
	}
}
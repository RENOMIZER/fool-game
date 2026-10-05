using UnityEngine;

public class MouseEventForwarder : MonoBehaviour
{
	private CardScript parentScript;

	private void Awake()
	{
		parentScript = GetComponentInParent<CardScript>();
	}

	private void OnMouseOver()
	{
		parentScript?.OnChildMouseOver();
	}

	private void OnMouseEnter()
	{
		parentScript?.OnChildMouseEnter();
	}
	private void OnMouseExit()
	{
		parentScript?.OnChildMouseExit();
	}
}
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
		if (parentScript != null)
			parentScript.OnChildMouseOver();
	}

	private void OnMouseEnter()
	{
		if (parentScript != null)
			parentScript.OnChildMouseEnter();
	}
	private void OnMouseExit()
	{
		if (parentScript != null)
			parentScript.OnChildMouseExit();
	}
}
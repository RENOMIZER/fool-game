using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SuitDecalController : MonoBehaviour
{
	private int animationHash = Animator.StringToHash("Base Layer.Change");
	private DecalProjector projector;
	private Animator animator;

	public void Awake()
	{
		transform.Rotate(0, 0, UnityEngine.Random.Range(0, 360));

		projector = GetComponent<DecalProjector>();
		animator = GetComponent<Animator>();
	}

	public void Update()
	{
		transform.Rotate(0, 0, 5 * Time.deltaTime);
	}

	public IEnumerator SetDecal(CardSuit suit)
	{
		string path = $"Textures/{suit}sLight";

		projector.material.SetTexture("Base_Map", Resources.Load<Texture>(path));

		animator.Play(animationHash, 0, 0f);
		yield return null;

		while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
	}

	public void ClearDecal()
	{
		projector.material.SetTexture("Base_Map", Resources.Load<Texture>("Textures/NoLight"));
	}

	// private IEnumerator AnimateChange()
	// {
	// 	projector.size.Scale(new Vector3(0.5f, 0.5f, 0.5f));

	// 	yield return new WaitForSeconds(0.01f);

	// 	projector.size.Scale(new Vector3(2f, 2f, 2f));
	// }
}
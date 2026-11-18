using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class TableController : MonoBehaviour
{
	private Animator animator;

	void Awake()
	{
		animator = GetComponent<Animator>();
	}

	public IEnumerator PlayStateAndWait(string fullStateName)
	{
		int hash = Animator.StringToHash(fullStateName);

		animator.Play(hash, 0, 0f);
		yield return null;

		while (animator.GetCurrentAnimatorStateInfo(0).fullPathHash != hash)
		{
			yield return null;
		}

		while (animator.GetCurrentAnimatorStateInfo(0).fullPathHash == hash && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
	}

	public void PlayStateImmediate(string fullStateName)
	{
		animator.StopPlayback();
		animator.Play(Animator.StringToHash(fullStateName), 0, 0f);
	}
}

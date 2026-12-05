using System.Collections;
using UnityEngine;

public partial class GamblerController
{
	[SerializeField] private Animator animator;

	int idleAnimationHash = Animator.StringToHash("Idle");

	public IEnumerator PlayTransferCardsAndWait()
	{
		return PlayAnimationAndWait("Base Layer.Transfer Cards");
	}

	public IEnumerator PlayTakeCardsAndWait()
	{
		return PlayAnimationAndWait("Base Layer.Take Cards");
	}

	public IEnumerator PlayMoveCardsAndWait()
	{
		return PlayAnimationAndWait("Base Layer.Play Cards");
	}

	public void PlayGameOverAndWait()
	{
		int hash = Animator.StringToHash("Base Layer.Game Over");

		animator.Play(hash, 0, 0f);
	}

	private IEnumerator PlayAnimationAndWait(string fullStateName)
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

		animator.Play(idleAnimationHash);
	}
}
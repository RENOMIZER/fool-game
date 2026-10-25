using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationOrchestrator : MonoBehaviour
{
	public bool isAnimationPlaying = false;
	[NonSerialized] public Queue<Func<IEnumerator>> queue = new();

	public void Enqueue(Func<IEnumerator> action)
	{
		queue.Enqueue(action);

		if (!isAnimationPlaying) StartCoroutine(ProcessQueue());
	}

	public void Enqueue(Action action)
	{
		queue.Enqueue(() => WrapAndEnqueue(action));

		if (!isAnimationPlaying) StartCoroutine(ProcessQueue());
	}

	private IEnumerator WrapAndEnqueue(Action action)
	{
		action.Invoke();

		yield break;
	}

	public void EnqueueParallel(params Func<IEnumerator>[] actions)
	{
		Enqueue(() => RunParallel(actions));
	}

	private IEnumerator ProcessQueue()
	{
		isAnimationPlaying = true;

		while (queue.Count > 0)
		{
			Func<IEnumerator> action = queue.Dequeue();
			yield return StartCoroutine(action());
		}

		isAnimationPlaying = false;
	}

	private IEnumerator RunParallel(Func<IEnumerator>[] actions)
	{
		if (actions.Length == 0) yield break;

		int remaining = actions.Length;

		foreach (Func<IEnumerator> action in actions)
		{
			StartCoroutine(RunAndSignal(action, () => remaining--));
		}

		while (remaining > 0) yield return null;
	}

	private IEnumerator RunAndSignal(Func<IEnumerator> action, Action completed)
	{
		yield return StartCoroutine(action());
		completed();
	}
}
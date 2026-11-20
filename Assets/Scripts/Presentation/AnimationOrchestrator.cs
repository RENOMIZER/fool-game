
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationOrchestrator : MonoBehaviour
{
	public bool isAnimationPlaying = false;

	[NonSerialized] public Queue<Func<IEnumerator>> queue = new();

	private readonly List<Coroutine> activeCoroutines = new();

	private Coroutine processCoroutine;

	public void Enqueue(Func<IEnumerator> action)
	{
		queue.Enqueue(action);

		if (!isAnimationPlaying)
			processCoroutine = StartCoroutine(ProcessQueue());
	}

	public void Enqueue(Action action)
	{
		queue.Enqueue(() => WrapAndEnqueue(action));

		if (!isAnimationPlaying)
			processCoroutine = StartCoroutine(ProcessQueue());
	}

	private IEnumerator WrapAndEnqueue(Action action)
	{
		action.Invoke();
		yield break;
	}

	public void EnqueueParallel(List<Func<IEnumerator>> actions)
	{
		Enqueue(() => RunParallel(actions));
	}

	private IEnumerator ProcessQueue()
	{
		isAnimationPlaying = true;

		while (queue.Count > 0)
		{
			Func<IEnumerator> action = queue.Dequeue();

			Coroutine coroutine = StartCoroutine(action());
			activeCoroutines.Add(coroutine);

			yield return coroutine;

			activeCoroutines.Remove(coroutine);
		}

		isAnimationPlaying = false;
		processCoroutine = null;
	}

	private IEnumerator RunParallel(List<Func<IEnumerator>> actions)
	{
		if (actions.Count == 0)
			yield break;

		int remaining = actions.Count;

		foreach (Func<IEnumerator> action in actions)
		{
			Coroutine coroutine = StartCoroutine(
					RunAndSignal(action, () => remaining--)
			);

			activeCoroutines.Add(coroutine);
		}

		while (remaining > 0)
			yield return null;
	}

	private IEnumerator RunAndSignal(Func<IEnumerator> action, Action completed)
	{
		yield return StartCoroutine(action());
		completed();
	}

	public void StopAllAnimations()
	{
		// Stop every tracked animation coroutine.
		foreach (Coroutine coroutine in activeCoroutines)
		{
			if (coroutine != null)
				StopCoroutine(coroutine);
		}

		activeCoroutines.Clear();

		// Stop the queue processor.
		if (processCoroutine != null)
		{
			StopCoroutine(processCoroutine);
			processCoroutine = null;
		}

		// Discard pending animations.
		queue.Clear();

		isAnimationPlaying = false;
	}

	public void WaitUntil(Func<bool> condition)
	{
		Enqueue(() => StallQueue(condition));
	}

	private IEnumerator StallQueue(Func<bool> condition)
	{
		while (!condition.Invoke())
		{
			yield return null;
		}
	}
}

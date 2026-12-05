using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationOrchestrator : MonoBehaviour
{
	[field: SerializeField] public bool IsAnimationPlaying { private set; get; }
	[field: SerializeField] public bool IsAnimationHalted { private set; get; }

	[NonSerialized] public Queue<Func<IEnumerator>> queue = new();

	private readonly List<Coroutine> activeCoroutines = new();
	private Coroutine processCoroutine;

	public void HaltAnimations(bool isHalted)
	{
		if (IsAnimationHalted == isHalted) return;

		IsAnimationHalted = isHalted;
	}

	public void Enqueue(Func<IEnumerator> action)
	{
		queue.Enqueue(action);

		if (!IsAnimationPlaying && processCoroutine == null) processCoroutine = StartCoroutine(ProcessQueue());
	}

	public void Enqueue(Action action)
	{
		queue.Enqueue(() => Wrap(action));

		if (!IsAnimationPlaying && processCoroutine == null) processCoroutine = StartCoroutine(ProcessQueue());
	}

	public IEnumerator Wrap(Action action)
	{
		yield return WaitWhileHalted();
		action?.Invoke();
		yield break;
	}

	public void EnqueueParallel(List<Func<IEnumerator>> actions)
	{
		Enqueue(() => RunParallel(actions));
	}

	public IEnumerator WaitWhileHalted()
	{
		while (IsAnimationHalted) yield return null;
	}

	private IEnumerator ProcessQueue()
	{
		IsAnimationPlaying = true;

		while (queue.Count > 0)
		{
			yield return WaitWhileHalted();

			Func<IEnumerator> action = queue.Dequeue();
			if (action == null) continue;

			Coroutine coroutine = StartCoroutine(RunTracked(action()));
			yield return coroutine;
		}

		IsAnimationPlaying = false;
		processCoroutine = null;
	}

	private IEnumerator RunParallel(List<Func<IEnumerator>> actions)
	{
		yield return WaitWhileHalted();

		if (actions == null || actions.Count == 0) yield break;

		int remaining = actions.Count;

		foreach (Func<IEnumerator> action in actions)
		{
			if (action == null)
			{
				remaining--;
				continue;
			}

			StartCoroutine(RunAndSignal(action, () => remaining--));
		}

		while (remaining > 0)
		{
			yield return WaitWhileHalted();
			yield return null;
		}
	}

	private IEnumerator RunTracked(IEnumerator routine)
	{
		Coroutine inner = StartCoroutine(routine);
		activeCoroutines.Add(inner);

		yield return inner;

		activeCoroutines.Remove(inner);
	}

	private IEnumerator RunAndSignal(Func<IEnumerator> action, Action completed)
	{
		yield return WaitWhileHalted();
		yield return StartCoroutine(action());
		completed?.Invoke();
	}

	public void StopAllAnimations()
	{
		foreach (Coroutine coroutine in activeCoroutines)
		{
			if (coroutine != null) StopCoroutine(coroutine);
		}

		activeCoroutines.Clear();

		if (processCoroutine != null)
		{
			StopCoroutine(processCoroutine);
			processCoroutine = null;
		}

		queue.Clear();
		IsAnimationHalted = false;
		IsAnimationPlaying = false;
	}

	public IEnumerator Wait(float duration)
	{
		float elapsed = 0f;

		while (elapsed < duration)
		{
			if (!IsAnimationHalted)
			{
				elapsed += Time.unscaledDeltaTime;
			}

			yield return null;
		}
	}
}

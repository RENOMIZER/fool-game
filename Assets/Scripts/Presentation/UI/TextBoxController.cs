using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TextBoxController : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI textMesh;
	[SerializeField] private Image arrow;
	[SerializeField] private AudioSource audioSource;
	[SerializeField] private AudioClip blipSource;

	private bool isPrinting = false;
	private bool isWaiting = false;
	private readonly Queue<Tuple<string, float, bool>> textQueue = new();

	private static InputAction leftClick;
	private Coroutine printCoroutine;

	public bool IsQueueEmpty { private set; get; }
	public event Action OnEmptyQueue;

	void OnEnable()
	{
		audioSource.clip = blipSource;

		ClearText();

		leftClick = InputSystem.actions.FindAction("Play");
		leftClick.performed += OnLeftClick;
	}

	void OnDisable()
	{
		leftClick.performed -= OnLeftClick;
	}

	void Update()
	{
		if (!isWaiting && textQueue.TryPeek(out var text))
		{
			printCoroutine = StartCoroutine(PrintString(text.Item1, text.Item2, text.Item3));
			isWaiting = true;
		}
	}

	private void OnLeftClick(InputAction.CallbackContext context)
	{
		if (printCoroutine != null) StopCoroutine(printCoroutine);

		if (isPrinting)
		{
			isPrinting = false;

			SetText(textQueue.Peek().Item1);
			ShowArrow();

			return;
		}

		textQueue.TryDequeue(out var _);

		ClearText();
		HideArrow();

		isWaiting = false;

		if (!IsQueueEmpty && textQueue.Count == 0)
		{
			IsQueueEmpty = true;

			OnEmptyQueue?.Invoke();
		}
	}

	public void EnqueueText(params string[] text)
	{
		IsQueueEmpty = false;

		foreach (string t in text)
		{
			textQueue.Enqueue(new(t, 0.15f, false));
		}
	}

	public void EnqueueText(params Tuple<string, float, bool>[] text)
	{
		IsQueueEmpty = false;

		foreach (var t in text)
		{
			textQueue.Enqueue(new(t.Item1, t.Item2, t.Item3));
		}
	}

	private void SetText(string text)
	{
		textMesh.text = text;
	}

	private void ClearText()
	{
		textMesh.text = "";
	}

	private void HideArrow()
	{
		arrow.enabled = false;
	}

	private void ShowArrow()
	{
		arrow.enabled = true;
	}

	private IEnumerator PrintString(string text, float speedSeconds, bool isMute)
	{
		if (isPrinting) yield return null;

		isPrinting = true;

		HideArrow();

		foreach (char c in text)
		{
			textMesh.text += c;

			if (!isMute) StartCoroutine(PlayBlip(speedSeconds));

			if (c == '!' || c == '?' || c == '.')
				yield return new WaitForSeconds(speedSeconds * 2f);
			else if (c == ',')
				yield return new WaitForSeconds(speedSeconds * 1.5f);

			yield return new WaitForSeconds(speedSeconds);
		}

		isPrinting = false;

		ShowArrow();
	}

	private IEnumerator PlayBlip(float lengthSeconds)
	{
		audioSource.Stop();
		audioSource.time = UnityEngine.Random.Range(0, blipSource.length - lengthSeconds);

		float targetVolume = 0.2f;
		audioSource.volume = 0f;
		audioSource.Play();

		float elapsed = 0f;
		while (elapsed < lengthSeconds)
		{
			float inLevel = lengthSeconds / 3 > 0f
								? Mathf.Clamp01(elapsed / (lengthSeconds / 3))
								: 1f;

			float outLevel = lengthSeconds / 3 > 0f
					? Mathf.Clamp01((lengthSeconds - elapsed) / (lengthSeconds / 3))
					: 1f;

			audioSource.volume = targetVolume * Mathf.Min(inLevel, outLevel);

			yield return null;
			elapsed += Time.deltaTime;
		}

		audioSource.volume = targetVolume;

		audioSource.Stop();
	}
}

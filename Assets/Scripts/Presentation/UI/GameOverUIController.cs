using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUIController : MonoBehaviour
{
	public bool IsReady { get; private set; }

	public event Action OnRestartRequested;
	public event Action OnExitRequested;

	[SerializeField] private CanvasGroup buttonsContainer;
	[SerializeField] private CanvasGroup tint;
	[SerializeField] private CanvasGroup label;
	[SerializeField] private Button restart;
	[SerializeField] private Button exit;

	void OnEnable()
	{
		restart.onClick.AddListener(() => OnRestartRequested?.Invoke());
		exit.onClick.AddListener(() => OnExitRequested?.Invoke());
	}

	void OnDisable()
	{
		restart.onClick.RemoveAllListeners();
		exit.onClick.RemoveAllListeners();
	}

	public IEnumerator FadeInLabel(float duration = 0.5f)
	{
		return UIAnimationUtility.EaseFloat(alpha => label.alpha = alpha, duration, 0, 1);
	}

	public IEnumerator FadeInButtons(float duration = 0.5f)
	{
		return UIAnimationUtility.EaseFloat(alpha => buttonsContainer.alpha = alpha, duration, 0, 1);
	}

	public IEnumerator FadeInTint(float duration = 0.5f, float afterDelay = 1f)
	{
		return UIAnimationUtility.EaseFloat(alpha => tint.alpha = alpha, duration, 0, 1);
	}
}
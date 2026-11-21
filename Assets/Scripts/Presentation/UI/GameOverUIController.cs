using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class GameOverUIController : MonoBehaviour
{
	public bool IsReady { get; private set; }

	public event Action OnRestartRequested;
	public event Action OnExitRequested;

	private VisualElement buttonsContainer;
	private VisualElement tint;
	private Label label;
	private Button restart;
	private Button exit;

	void Awake()
	{
		GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
	}

	public void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
	{
		if (root == null) return;

		buttonsContainer = root.Q<VisualElement>("buttons");
		tint = root.Q<VisualElement>("tint");
		label = root.Q<Label>("label");
		restart = root.Q<Button>("restart");
		exit = root.Q<Button>("exit");

		if (restart != null)
		{
			restart.clicked -= OnRestartRequested;
			restart.clicked += OnRestartRequested;
		}

		if (exit != null)
		{
			exit.clicked -= OnExitRequested;
			exit.clicked += OnExitRequested;
		}

		IsReady = true;
	}

	public IEnumerator FadeInLabel(float duration = 0.5f)
	{
		return UIAnimationUtility.FadeInElement(label, duration);
	}

	public IEnumerator FadeInButtons(float duration = 0.5f)
	{
		return UIAnimationUtility.FadeInElement(buttonsContainer, duration);
	}

	public IEnumerator FadeInTint(float duration = 0.5f, float afterDelay = 1f)
	{
		return UIAnimationUtility.FadeInElement(tint, duration, afterDelay: afterDelay);
	}
}
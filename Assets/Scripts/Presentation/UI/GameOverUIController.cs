using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class GameOverUIController : MonoBehaviour
{
	public bool IsReady { get; private set; }

	private VisualElement tint;
	private VisualElement backdrop;
	private VisualElement buttonsContainer;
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

		tint = root.Q<VisualElement>("tint");
		backdrop = root.Q<VisualElement>("backdrop");
		buttonsContainer = root.Q<VisualElement>("buttons");
		label = root.Q<Label>("label");
		restart = root.Q<Button>("restart");
		exit = root.Q<Button>("exit");

		IsReady = tint != null && backdrop != null && buttonsContainer != null && label != null;
	}

	public IEnumerator FadeInTint(float duration = 0.5f, float pause = 1f)
	{
		backdrop.style.visibility = Visibility.Hidden;
		tint.style.visibility = Visibility.Visible;
		tint.style.opacity = 0f;

		float elapsed = 0f;
		const float targetOpacity = 0.45f;

		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			tint.style.opacity = Mathf.Lerp(0f, targetOpacity, elapsed / duration);
			yield return null;
		}

		tint.style.opacity = targetOpacity;

		yield return new WaitForSeconds(pause);
	}

	public IEnumerator ShowGameOverBackdrop(float pause)
	{
		tint.style.visibility = Visibility.Hidden;
		backdrop.style.visibility = Visibility.Visible;
		backdrop.style.opacity = 1f;

		yield return new WaitForSeconds(pause);
	}

	public IEnumerator FadeInLabel(float duration = 0.5f)
	{
		label.style.opacity = 0f;

		float elapsed = 0f;
		const float targetOpacity = 1f;

		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			label.style.opacity = Mathf.Lerp(0f, targetOpacity, elapsed / duration);
			yield return null;
		}

		label.style.opacity = targetOpacity;
	}

	public IEnumerator FadeInButtons(float duration = 0.5f)
	{
		buttonsContainer.style.opacity = 0f;

		float elapsed = 0f;
		const float targetOpacity = 1f;

		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			buttonsContainer.style.opacity = Mathf.Lerp(0f, targetOpacity, elapsed / duration);
			yield return null;
		}

		buttonsContainer.style.opacity = targetOpacity;
	}
}
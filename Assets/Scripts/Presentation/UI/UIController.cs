using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class UIController : MonoBehaviour
{
	[SerializeField] private AnimationCurve aberrationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
	[SerializeField] private AnimationCurve tintCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
	[SerializeField] private AnimationCurve fovCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
	[SerializeField] private GamblerController humanPlayer;
	[SerializeField] private Volume volume;
	[SerializeField] private Camera camera;
	private GameController gameController;

	private Button takeButton;
	private VisualElement tint;

	void Awake()
	{
		GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
	}

	public void Init(GameController gameController)
	{
		this.gameController = gameController;
	}

	public void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
	{
		if (root == null) return;

		takeButton = root.Q<Button>("take");
		tint = root.Q<VisualElement>("tint");

		if (takeButton != null)
		{
			takeButton.clicked -= OnTakeClicked;
			takeButton.clicked += OnTakeClicked;
		}
	}

	private void OnTakeClicked()
	{
		if (!humanPlayer.IsAllowed || !gameController.IsAttacking) return;

		gameController.TakeCards(humanPlayer);
	}

	private IEnumerator FadeInVolumeEffect<TComponent>(Func<TComponent, ClampedFloatParameter> getParameter, float duration = 0.5f,
		float targetIntensity = 1f, AnimationCurve animationCurve = null, float startIntensity = 0f) where TComponent : VolumeComponent
	{
		if (!volume.profile.TryGet(out TComponent component) || component == null) yield break;

		ClampedFloatParameter parameter = getParameter(component);
		if (parameter == null) yield break;

		yield return UIAnimationUtility.EaseFloat(value => parameter.value = value, duration, targetIntensity, animationCurve, startIntensity);
	}

	public IEnumerator FadeInTint(float duration = 0.5f, float targetOpacity = 1f)
	{
		yield return UIAnimationUtility.FadeInElement(tint, duration, targetOpacity, animationCurve: tintCurve);
	}

	public IEnumerator FadeInAberration(float duration = 0.5f, float targetIntensity = 1f)
	{
		yield return FadeInVolumeEffect<ChromaticAberration>(effect => effect.intensity, duration, targetIntensity, aberrationCurve);
	}

	public IEnumerator FadeInVignette(float duration = 0.5f, float targetIntensity = 1f)
	{
		yield return FadeInVolumeEffect<Vignette>(effect => effect.intensity, duration, targetIntensity, aberrationCurve);
	}

	public IEnumerator FadeInZoom(float duration = 0.5f, float targetFov = 60f)
	{
		yield return UIAnimationUtility.EaseFloat(value => camera.fieldOfView = value, duration, targetFov, fovCurve, 60);
	}

	public IEnumerator ShowBlackScreen()
	{
		tint.style.backgroundColor = Color.black;
		tint.style.opacity = 1f;
		tint.style.visibility = Visibility.Visible;

		takeButton.style.visibility = Visibility.Hidden;

		yield return null;
	}
}
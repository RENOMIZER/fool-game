using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
	[SerializeField] private AnimationCurve aberrationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
	[SerializeField] private AnimationCurve tintCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
	[SerializeField] private AnimationCurve fovCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
	[SerializeField] private GamblerController humanPlayer;
	[SerializeField] private Volume volume;
	[SerializeField] private Camera camera;
	private GameController gameController;

	[SerializeField] private Button takeButton;
	[SerializeField] private CanvasGroup tint;

	public void Init(GameController gameController)
	{
		this.gameController = gameController;
	}

	void OnEnable()
	{
		takeButton.onClick.AddListener(OnTakeClicked);
	}

	void OnDisable()
	{
		takeButton.onClick.RemoveAllListeners();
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

		yield return UIAnimationUtility.EaseFloat(value => parameter.value = value, duration, startIntensity, targetIntensity, animationCurve);
	}

	public IEnumerator FadeInTint(float duration = 0.5f, float targetOpacity = 1f)
	{
		yield return UIAnimationUtility.EaseFloat(alpha => tint.alpha = alpha, duration, 0f, targetOpacity, tintCurve);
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
		yield return UIAnimationUtility.EaseFloat(value => camera.fieldOfView = value, duration, 60, targetFov, fovCurve);
	}

	public void ShowBlackScreen(bool isShown)
	{
		if (isShown)
		{
			tint.GetComponent<Image>().color = Color.black;
			tint.alpha = 1f;

			takeButton.gameObject.SetActive(false);

			return;
		}

		tint.GetComponent<Image>().color = Color.red;
		tint.alpha = 0f;

		takeButton.gameObject.SetActive(true);
	}
}
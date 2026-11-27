using System;
using System.Collections;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UIElements;

public static class UIAnimationUtility
{
	public static IEnumerator EaseFloat(Action<float> setValue, float duration = 0.5f, float targetValue = 1f, AnimationCurve animationCurve = null, float startValue = 0f)
	{
		setValue(startValue);
		float elapsed = 0f;

		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;

			if (animationCurve != null)
			{
				float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;
				float easedT = animationCurve.Evaluate(t);

				setValue(Mathf.Lerp(startValue, targetValue, easedT));
			}
			else
			{
				setValue(Mathf.Lerp(startValue, targetValue, elapsed / duration));
			}

			yield return null;
		}

		setValue(targetValue);
	}

	public static IEnumerator FadeInElement(VisualElement element, float duration,
		float targetOpacity = 1f, float? afterDelay = null, AnimationCurve animationCurve = null)
	{
		element.style.opacity = 0f;
		element.style.visibility = Visibility.Visible;

		float elapsed = 0f;

		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;

			if (animationCurve != null)
			{
				float t = Mathf.Clamp01(elapsed / duration);
				float easedT = animationCurve.Evaluate(t);

				element.style.opacity = Mathf.Lerp(0f, targetOpacity, easedT);
			}
			else
			{
				element.style.opacity = Mathf.Lerp(0f, targetOpacity, elapsed / duration);
			}

			yield return null;
		}

		element.style.opacity = targetOpacity;

		if (afterDelay != null)
		{
			yield return new WaitForSeconds(afterDelay.Value);
		}
	}
}
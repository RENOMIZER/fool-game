using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public static class UIAnimationUtility
{
	public static IEnumerator FadeInElement(VisualElement element, float duration, float targetOpacity = 1f, float? afterDelay = null)
	{
		element.style.opacity = 0f;
		element.style.visibility = Visibility.Visible;

		float elapsed = 0f;

		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			element.style.opacity = Mathf.Lerp(0f, targetOpacity, elapsed / duration);
			yield return null;
		}

		element.style.opacity = targetOpacity;

		if (afterDelay != null)
		{
			yield return new WaitForSeconds(afterDelay.Value);
		}
	}
}
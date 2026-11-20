using UnityEngine;

public class CardAppearance : MonoBehaviour
{
	public bool IsBurning { get; private set; }

	private Material[] materials;

	private float duration;
	private float elapsed;

	void Start()
	{
		materials = GetComponentInChildren<Renderer>().materials;
	}

	void Update()
	{
		if (!IsBurning) return;

		elapsed += Time.deltaTime;

		float t = Mathf.Clamp01(elapsed / duration);

		float dissolveFraction = Mathf.Lerp(0, 1, t);

		foreach (var material in materials) material.SetFloat("_Dissolve", dissolveFraction);

		if (dissolveFraction >= 0.7) FinishBurning();
	}

	public void Burn(float duration = 1f)
	{
		if (materials.Length == 0) return;

		this.duration = Mathf.Max(0, duration);
		elapsed = 0;

		IsBurning = true;

		if (duration == 0) FinishBurning();
	}

	private void FinishBurning()
	{
		IsBurning = false;
	}
}
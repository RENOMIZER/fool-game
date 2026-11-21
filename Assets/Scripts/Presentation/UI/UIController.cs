using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class UIController : MonoBehaviour
{
	[SerializeField] private GamblerController humanPlayer;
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

	public IEnumerator FadeInTint(float duration = 0.5f, float targetOpacity = 1f)
	{
		return UIAnimationUtility.FadeInElement(tint, duration, targetOpacity);
	}
}
using UnityEngine.UIElements;

public class UIController
{
	Button takeButton;

	public UIController(PanelRenderer panelRenderer)
	{
		if (panelRenderer != null) panelRenderer.RegisterUIReloadCallback(OnUIReload);
	}

	void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
	{
		if (root == null) return;

		takeButton = root.Q<Button>("take");

		if (takeButton != null)
		{
			takeButton.clicked -= OnTakeClicked;
			takeButton.clicked += OnTakeClicked;
		}
	}

	void OnTakeClicked()
	{
		if (GlobalState.Instance.humanPlayer == null || GlobalState.Instance.playerTurn != GlobalState.Instance.humanPlayer || !GlobalState.Instance.isAttacking) return;

		GlobalState.Instance.GameController.TakeCards();
	}
}
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class UIController : MonoBehaviour
{
	[SerializeField] private GamblerController humanPlayer;
	private GameController _gameController;

	private Button takeButton;

	void Awake()
	{
		GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
	}

	public void Init(GameController gameController)
	{
		_gameController = gameController;
	}

	public void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
	{
		if (root == null) return;

		takeButton = root.Q<Button>("take");

		if (takeButton != null)
		{
			takeButton.clicked -= OnTakeClicked;
			takeButton.clicked += OnTakeClicked;
		}
	}

	private void OnTakeClicked()
	{
		if (!humanPlayer.IsAllowed || !_gameController.IsAttacking) return;

		_gameController.TakeCards(humanPlayer);
	}
}
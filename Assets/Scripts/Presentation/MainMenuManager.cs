using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
	[SerializeField] private AnimationOrchestrator animationOrchestrator;

	[SerializeField] private Button continueButton;
	[SerializeField] private Button newGameButton;
	[SerializeField] private Button settingsButton;
	[SerializeField] private Button exitButton;
	[SerializeField] private CanvasGroup tint;

	void OnEnable()
	{
		continueButton.onClick.AddListener(HandleOnClickContinue);
		newGameButton.onClick.AddListener(HandleOnClickNewGame);
		settingsButton.onClick.AddListener(HandleOnClickSettings);
		exitButton.onClick.AddListener(HandleOnClickExit);
	}

	void OnDisable()
	{
		continueButton.onClick.RemoveAllListeners();
		newGameButton.onClick.RemoveAllListeners();
		settingsButton.onClick.RemoveAllListeners();
		exitButton.onClick.RemoveAllListeners();
	}

	void HandleOnClickContinue() { }
	void HandleOnClickNewGame()
	{
		tint.GetComponent<Image>().raycastTarget = true;

		animationOrchestrator.Enqueue(() => UIAnimationUtility.EaseFloat(alpha => tint.alpha = alpha, 2f, 0, 1));
		animationOrchestrator.Enqueue(() => SceneManager.LoadScene("IntroScene"));
	}
	void HandleOnClickSettings() { }
	void HandleOnClickExit() { }
}

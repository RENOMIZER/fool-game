using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
	[SerializeField] private GameOverUIController gameOverUIController;
	[SerializeField] private AnimationOrchestrator animationOrchestrator;

	void OnEnable()
	{
		if (gameOverUIController != null)
		{
			gameOverUIController.OnRestartRequested += HandleRestartRequested;
			gameOverUIController.OnExitRequested += HandleExitRequested;
		}
	}

	void OnDisable()
	{
		if (gameOverUIController != null)
		{
			gameOverUIController.OnRestartRequested -= HandleRestartRequested;
			gameOverUIController.OnExitRequested -= HandleExitRequested;
		}
	}

	void Start()
	{
		animationOrchestrator.Enqueue(() => new WaitUntil(() => gameOverUIController.IsReady));

		animationOrchestrator.Enqueue(() => gameOverUIController.FadeInLabel(1f));
		animationOrchestrator.Enqueue(() => gameOverUIController.FadeInButtons(0.5f));
	}

	void HandleRestartRequested()
	{
		animationOrchestrator.Enqueue(() => gameOverUIController.FadeInTint(1f, 1f));
		animationOrchestrator.Enqueue(() => SceneManager.LoadScene("MainScene"));
	}

	void HandleExitRequested()
	{
		animationOrchestrator.Enqueue(() => gameOverUIController.FadeInTint(2f, 0f));
		animationOrchestrator.Enqueue(() => GameCycleUtility.QuitApplication());
	}
}
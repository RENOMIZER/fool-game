using UnityEngine;

public class GameOverUIManager : MonoBehaviour
{
	[SerializeField] private GameOverUIController gameOverUIController;
	[SerializeField] private AnimationOrchestrator animationOrchestrator;

	void Start()
	{
		animationOrchestrator.WaitUntil(() => gameOverUIController.IsReady);
		animationOrchestrator.Enqueue(() => gameOverUIController.ShowGameOverBackdrop(1f));
		animationOrchestrator.Enqueue(() => gameOverUIController.FadeInLabel(1f));
		animationOrchestrator.Enqueue(() => gameOverUIController.FadeInButtons(0.5f));
	}
}
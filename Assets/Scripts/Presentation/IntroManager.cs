using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroManager : MonoBehaviour
{
	[SerializeField] private AudioSource audioSource;
	[SerializeField] private AudioClip audioClip;
	[SerializeField] private TextBoxController textBoxController;
	[SerializeField] private GameObject dealUI;
	[SerializeField] private Button acceptButton;
	[SerializeField] private Button declineButton;
	[SerializeField] private CanvasGroup tint;
	[SerializeField] private AnimationOrchestrator animationOrchestrator;

	void OnEnable()
	{
		acceptButton.onClick.AddListener(OnAcceptClick);
		declineButton.onClick.AddListener(OnDeclineClick);
	}

	void Start()
	{
		dealUI.SetActive(false);

		audioSource.clip = audioClip;
		audioSource.Play();

		audioSource.volume = 0;
		StartCoroutine(UIAnimationUtility.EaseFloat(volume => audioSource.volume = volume, 5f, 0f, .5f));

		animationOrchestrator.Enqueue(() => animationOrchestrator.Wait(5f));
		animationOrchestrator.Enqueue(() => textBoxController.EnqueueText(
			"Looks like you went a crooked road",
			"And met an unfortunate end.",
			"And as if it wasn't enough, you ended up here.",
			"In my abode.",
			"Although, the only one to blame for this is none other than yourself.",
			"You have been warned, haven't you?",
			"That greed and gluttony are deadly sins.",
			"Even so you decided to follow this path. You took a gamble believing you would win",
			"But you already lost the moment this thought came to your mind.",
			"...",
			"I want to make a deal.",
			"Nothing extraordinary.",
			"I want you to play a game.",
			"If you win - I will find you a torture less painful than that which has been prepared for you.",
			"If you lose...",
			"...",
			"Your soul will be completelly my to toy around. For eternity.",
			"Deal?"
		));
		animationOrchestrator.Enqueue(() => textBoxController.OnEmptyQueue += HandleTextBoxQueueEmpty);
	}

	private void HandleTextBoxQueueEmpty()
	{
		dealUI.SetActive(true);
	}

	private void HandleAcceptTextBoxQueueEmpty()
	{
		animationOrchestrator.EnqueueParallel(new() {
			() => UIAnimationUtility.EaseFloat(volume => audioSource.volume = volume, 5f, .5f, 0f),
			() => UIAnimationUtility.EaseFloat(alpha => tint.alpha = alpha, 5f, 0, 1)
		});

		animationOrchestrator.Enqueue(() => animationOrchestrator.Wait(2f));

		animationOrchestrator.Enqueue(() => SceneManager.LoadScene("MainScene"));
	}

	private void HandleDeclineTextBoxQueueEmpty()
	{
		animationOrchestrator.EnqueueParallel(new() {
			() => UIAnimationUtility.EaseFloat(volume => audioSource.volume = volume, 5f, .5f, 0f),
			() => UIAnimationUtility.EaseFloat(alpha => tint.alpha = alpha, 5f, 0, 1)
		});

		animationOrchestrator.Enqueue(() => animationOrchestrator.Wait(2f));

		animationOrchestrator.Enqueue(() => GameCycleUtility.QuitApplication());
	}

	private void OnAcceptClick()
	{
		dealUI.SetActive(false);

		textBoxController.OnEmptyQueue -= HandleTextBoxQueueEmpty;
		textBoxController.OnEmptyQueue += HandleAcceptTextBoxQueueEmpty;

		textBoxController.EnqueueText(
			"Then that's a deal.",
			"Please, follow here."
		);
	}

	private void OnDeclineClick()
	{
		dealUI.SetActive(false);

		textBoxController.OnEmptyQueue -= HandleTextBoxQueueEmpty;
		textBoxController.OnEmptyQueue += HandleDeclineTextBoxQueueEmpty;

		textBoxController.EnqueueText(
			"...",
			"Unfortunate, but I understand.",
			"This path led you here and you don't want to continue venturing it.",
			"Better late than never, am I right?",
			"Then, please, follow here..."
		);
	}
}

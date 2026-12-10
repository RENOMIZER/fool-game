using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.InputSystem.InputAction;

public class PauseUIController : MonoBehaviour
{
	[SerializeField] private Canvas pauseUI;
	[SerializeField] private Button continueButton;
	[SerializeField] private Button exitButton;
	[SerializeField] private AudioController audioController;

	public event Action OnExitToMainMenuRequested;

	InputAction pauseAction;

	void OnEnable()
	{
		pauseAction = InputSystem.actions.FindAction("Pause");

		pauseAction.performed += Pause;

		continueButton.onClick.AddListener(HidePause);
		exitButton.onClick.AddListener(ExitToMainMenu);
	}

	void OnDisable()
	{
		pauseAction.performed -= Pause;

		continueButton.onClick.RemoveAllListeners();
		exitButton.onClick.RemoveAllListeners();
	}

	void Pause(CallbackContext context)
	{
		if (!pauseUI.gameObject.activeSelf)
		{
			ShowPause();

			return;
		}

		HidePause();
	}

	void ShowPause()
	{
		pauseUI.gameObject.SetActive(true);
		Time.timeScale = 0;
		audioController.Pause();
	}

	void HidePause()
	{
		pauseUI.gameObject.SetActive(false);
		Time.timeScale = 1;
		audioController.Resume();
	}

	void ExitToMainMenu()
	{
		HidePause();
		OnExitToMainMenuRequested?.Invoke();
	}
}

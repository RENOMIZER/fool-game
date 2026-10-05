using UnityEngine;

public class PlayerScript : GamblerScript
{
	void Update()
	{
		if (GlobalState.Instance.gamblerScripts.Count == 0 || !GlobalState.Instance.isGameReady) return;

		if (GlobalState.Instance.gamblerScripts[GlobalState.Instance.PlayerTurn] != this) return;

		currentTurn = GlobalState.Instance.PlayerTurn;

		// If player is the last one
		if (GlobalState.Instance.gamblerScripts.Count == 1)
		{
			Debug.Log($"{gameObject.name} I'm the Fool");

			GlobalState.Instance.EndGame();

			return;
		}

		// If player is making first move
		if (GlobalState.Instance.firstTurn)
		{
			GlobalState.Instance.chooseCards = true;



			return;
		}

		// If player is attacking
		if (GlobalState.Instance.attackCards.Count == 0)
		{
			GlobalState.Instance.chooseCards = true;



			return;
		}

		// If player is defending
		GlobalState.Instance.chooseCards = true;


	}
}

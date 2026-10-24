using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	void Start()
	{
		StartGame();
	}

	void Update()
	{
		if (!GlobalState.Instance.isGameReady || GlobalState.Instance.GameController.gamblerScripts.Count == 0) return;

		if (!GlobalState.Instance.AnimationOrchestrator.isAnimationPlaying &&
				!GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn].isAllowed)
		{
			GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn].isAllowed = true;
		}
	}

	public void StartGame()
	{
		GlobalState.Instance.GameController.InitiateGame();

		/*
			Play card holders animations 
		**/
		TableView table = GameObject.FindGameObjectWithTag("Table").GetComponent<TableView>();

		GlobalState.Instance.AnimationOrchestrator.Enqueue(() => table.PlayStateAndWait("Base Layer.StayDown"));
		GlobalState.Instance.AnimationOrchestrator.Enqueue(() => table.PlayStateAndWait("Base Layer.SlideUp"));
		GlobalState.Instance.AnimationOrchestrator.Enqueue(() => table.PlayStateAndWait("Base Layer.StayUp"));

		GlobalState.Instance.AnimationOrchestrator.Enqueue(StartGameCoroutine);
	}

	private IEnumerator StartGameCoroutine()
	{
		GlobalState.Instance.isGameReady = true;

		yield break;
	}

	// public void MoveTableCards(List<Card> cards)
	// {
	// 	foreach (Card card in cards) GlobalState.Instance.GameController.spawnedCards
	// 		.Add(card, GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn].spawnedCards[card]);

	// 	GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn].cards.RemoveRange(cards);

	// 	MoveCards();
	// }

	// public void MoveTableCards(Card card)
	// {
	// 	GlobalState.Instance.GameController.spawnedCards.Add(card, GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn].spawnedCards[card]);

	// 	GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn].cards.Remove(card);

	// 	MoveCards();
	// }

	// private void MoveCards()
	// {
	// 	foreach (var card in GlobalState.Instance.GameController.spawnedCards.Values)
	// 	{
	// 		CardScript cardScript = card.GetComponent<CardScript>();

	// 		cardScript.targetLocalPosition = new Vector3(0f, -0.3411f, 0.3067f);
	// 		cardScript.targetLocalRotation = Quaternion.Euler(39, 0, 0);

	// 		GlobalState.Instance.AnimationOrchestrator.Enqueue(() => MoveCardsCoroutine(cardScript));
	// 	}
	// }

	// private IEnumerator MoveCardsCoroutine(CardScript cardScript)
	// {
	// 	yield return new WaitUntil(() =>
	// 		cardScript.transform.localPosition == cardScript.targetLocalPosition &&
	// 		cardScript.transform.localRotation == cardScript.targetLocalRotation);
	// }

	// public void ClearTableCards()
	// {
	// 	GlobalState.Instance.AnimationOrchestrator.Enqueue(ClearCardsCoroutine);
	// }

	// public IEnumerator ClearCardsCoroutine()
	// {
	// 	foreach (var card in GlobalState.Instance.GameController.spawnedCards.Values)
	// 	{
	// 		Destroy(card);
	// 	}

	// 	GlobalState.Instance.GameController.spawnedCards.Clear();

	// 	yield break;
	// }
}
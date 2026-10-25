using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	[NonSerialized] public Dictionary<Card, GameObject> spawnedCards = new();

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

		GlobalState.Instance.AnimationOrchestrator.Enqueue(() => GlobalState.Instance.isGameReady = true);
	}

	public void MoveCardsToTable(List<Card> cards)
	{
		GamblerScript currentPlayer = GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn];


		foreach (var card in cards)
		{
			spawnedCards.Add(card, currentPlayer.spawnedCards[card]);
			currentPlayer.cards.Remove(card);
			currentPlayer.spawnedCards.Remove(card);

			GlobalState.Instance.AnimationOrchestrator.Enqueue(() =>
				MoveCardAndWait(spawnedCards[card].GetComponent<CardScript>(), new Vector3(-0.094f, -0.212f, 0.189f), Quaternion.Euler(-39.481f, 180, 0))
			);
		}
	}

	IEnumerator MoveCardAndWait(CardScript card, Vector3? tagetLocalPosition = null, Quaternion? tagetLocalRotation = null)
	{
		if (tagetLocalPosition.HasValue)
			card.targetLocalPosition = tagetLocalPosition.Value;
		else
			card.targetLocalPosition = card.transform.localPosition;

		if (tagetLocalRotation.HasValue)
			card.targetLocalRotation = tagetLocalRotation.Value;
		else
			card.targetLocalRotation = card.transform.localRotation;

		yield return new WaitUntil(() =>
			Vector3.Distance(
				card.transform.localPosition,
				card.targetLocalPosition) < 0.001f &&
			Quaternion.Angle(
				card.transform.localRotation,
				card.targetLocalRotation) < 0.1f
		);
	}

	public void MoveCardsToTable(Card card)
	{
		GamblerScript currentPlayer = GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn];

		spawnedCards.Add(card, currentPlayer.spawnedCards[card]);
		currentPlayer.cards.Remove(card);
		currentPlayer.spawnedCards.Remove(card);

		GlobalState.Instance.AnimationOrchestrator.Enqueue(() =>
			MoveCardAndWait(spawnedCards[card].GetComponent<CardScript>(), new Vector3(-0.094f, -0.212f, 0.189f), Quaternion.Euler(-39.481f, 180, 0))
		);
	}

	public void MoveCardsToPlayer()
	{
		GamblerScript currentPlayer = GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn];

		foreach (var card in spawnedCards)
		{
			GlobalState.Instance.AnimationOrchestrator.Enqueue(() =>
				MoveCardAndWait(card.Value.GetComponent<CardScript>(), new Vector3(-0.094f, -0.312f, 0.189f), Quaternion.Euler(-39.481f, 180, 0))
			);

			currentPlayer.cards.Add(card.Key);
		}

		GlobalState.Instance.AnimationOrchestrator.Enqueue(() =>
		{
			foreach (var card in spawnedCards)
			{
				Destroy(card.Value);
			}

			spawnedCards.Clear();
		});
	}

	public void DeleteCards(List<Card> cards)
	{
		GamblerScript currentPlayer = GlobalState.Instance.GameController.gamblerScripts[GlobalState.Instance.playerTurn];

		foreach (var card in cards)
		{
			spawnedCards.Add(card, currentPlayer.spawnedCards[card]);
			currentPlayer.cards.Remove(card);
			currentPlayer.spawnedCards.Remove(card);

			GlobalState.Instance.AnimationOrchestrator.Enqueue(() =>
				MoveCardAndWait(spawnedCards[card].GetComponent<CardScript>(), new Vector3(-0.094f, -0.212f, 0.189f), Quaternion.Euler(-39.481f, 180, 0))
			);
		}

		GlobalState.Instance.AnimationOrchestrator.Enqueue(() =>
		{
			foreach (var card in spawnedCards)
			{
				Destroy(card.Value);
			}

			spawnedCards.Clear();
		});
	}
}
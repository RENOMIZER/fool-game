using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public interface IGamblerController
{
	bool IsAllowed { get; set; }
	bool IsBot { get; }
	string Name { get; }
	GameObject GameObject { get; }
	Transform HandPivot { get; }

	RangeObservableCollection<Card> Cards { get; }
	List<Card> SelectedCards { get; }
	Dictionary<Card, GameObject> SpawnedCards { get; }

	void Init(GameController gameController, AudioController audioController, GamblerStateDto dto = null);
	void ClearHand();
	void LightOff();
	void LightOn();
	void SetLightColor(Color color, int intensity);
	void OnHumanCardPlayed(Card card, bool isSelected);

	IEnumerator PlayTransferCardsAndWait();
	IEnumerator PlayTakeCardsAndWait();
	IEnumerator PlayMoveCardsAndWait();
	void PlayGameOverAndWait();
}
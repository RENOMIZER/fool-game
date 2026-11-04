using System.Collections.ObjectModel;
using UnityEngine;

public interface IGambler
{
	string Name { get; }
	bool IsAllowed { get; set; }
	bool IsBot { get; }
	RangeObservableCollection<Card> Cards { get; }
	void ClearHand();
	void LightOff();
	void SetLightColor(Color color);
}
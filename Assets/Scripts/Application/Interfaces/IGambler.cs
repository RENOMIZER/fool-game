using System.Collections.ObjectModel;

public interface IGambler
{
	string Name { get; }
	bool IsAllowed { get; set; }
	bool IsBot { get; }
	RangeObservableCollection<Card> Cards { get; }
	void ClearHand();
}
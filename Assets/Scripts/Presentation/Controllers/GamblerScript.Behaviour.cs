using System.Collections.Generic;
using System.Linq;
using UnityEngine;

partial class GamblerScript
{
	private GameController _gameController;

	public void InitController(GameController gameController)
	{
		_gameController = gameController;
	}

	void BotBehaviour()
	{
		if (_gameController == null) return;

		if (_gameController.IsAttacking)
		{
			Debug.Log($"{name} is deffending");

			bool unsuccessfulDef = false;

			List<Card> remainingCards = new(_cards);
			foreach (Card attackCard in _gameController.tableCards)
			{
				Card defendCard = remainingCards
					.Where(c => c.Suit == attackCard.Suit && (c.Price > attackCard.Price || c.Price == CardPrice.Ace && attackCard.Price == CardPrice.King))
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (defendCard.Equals(default(Card)) && attackCard.Suit != _gameController.TrumpCard.Suit)
				{
					defendCard = remainingCards
						.Where(c => c.Suit == _gameController.TrumpCard.Suit)
						.OrderBy(c => c.Price)
						.FirstOrDefault();
				}

				if (defendCard.Equals(default(Card)))
				{
					unsuccessfulDef = true;
					break;
				}

				selectedCards.Add(defendCard);
				remainingCards.Remove(defendCard);
			}

			if (unsuccessfulDef)
			{
				selectedCards.Clear();

				Card transferCard = _cards
					.Where(c => c.Price == _gameController.tableCards[0].Price)
					.OrderBy(c => c.Price)
					.FirstOrDefault();

				if (transferCard.Equals(default(Card)))
				{
					_gameController.TakeCards(this);
				}
				else
				{
					selectedCards.Add(transferCard);
					_gameController.PlayCards(selectedCards, this);
				}
			}
			else
			{
				_gameController.PlayCards(selectedCards, this);
			}

			selectedCards.Clear();

			CheckForExit(_gameController);

			return;
		}

		Debug.Log($"{name} is attacking");

		Dictionary<CardPrice, List<Card>> cardsByPrice = new();
		foreach (Card card in _cards)
		{
			if (!cardsByPrice.TryGetValue(card.Price, out var list)) cardsByPrice[card.Price] = new List<Card>();

			cardsByPrice[card.Price].Add(card);
		}

		int randomIndex = Random.Range(0, cardsByPrice.Values.Count);
		_gameController.PlayCards(cardsByPrice.Values.ElementAt(randomIndex), this);

		selectedCards.Clear();

		CheckForExit(_gameController);

		return;
	}

	void PlayerBehaviour()
	{

	}

	public void OnHumanCardClicked(Card card, bool isSelected)
	{
		if (_gameController == null) return;

		if (!isSelected)
		{
			selectedCards.Add(card);
		}

		Fail fail = _gameController.PlayCards(selectedCards, this);

		if (fail != Fail.None)
		{
			Debug.Log($"Card play failed: {fail}");

			foreach (var cardObject in SpawnedCards.Values)
			{
				cardObject.GetComponent<CardScript>().ResetCardState();
			}
		}
		else
		{
			CheckForExit(_gameController);

			IsAllowed = false;
		}

		selectedCards.Clear();
	}

	public void OnHumanCardSelected()
	{
		HandlePlayerSelect?.Invoke();
	}
}
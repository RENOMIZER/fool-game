using UnityEngine;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System;
using System.Linq;
using TMPro;


public class PlayerScript : MonoBehaviour
{
  const float CARD_GAP = 0.1f;
  const float CARD_ROTATION = 5f;

  [NonSerialized] public ObservableCollection<Card> cards = new();
  [NonSerialized] public Dictionary<Card, GameObject> spawnedCards = new();
  public bool isBot = true;
  public bool isThinking = false;
  public GameObject cardPrefab;
  public Transform handPivot;

  readonly List<Card> trumpCards = new();

  void Start()
  {

  }

  void Update()
  {
    if (GlobalState.Instance.playerScripts.Count == 0) return;

    if (GlobalState.Instance.playerScripts[GlobalState.Instance.PlayerTurn] != this) return;

    if (isThinking == true) return;

    if (cards.Count == 0)
    {
      Debug.Log($"{gameObject.name} I'm out");

      GlobalState.Instance.LeaveGame(GlobalState.Instance.PlayerTurn);

      return;
    }

    if (GlobalState.Instance.playerScripts.Count == 1)
    {
      Debug.Log($"{gameObject.name} I'm the Fool");

      GlobalState.Instance.EndGame();

      return;
    }

    Debug.Log($"{gameObject.name} my turn");

    isThinking = true;

    if (GlobalState.Instance.firstTurn)
    {
      Dictionary<CardPrice, List<Card>> cardsByPrice = new();
      foreach (Card card in cards)
      {
        if (!cardsByPrice.TryGetValue(card.Price, out var list))
        {
          cardsByPrice[card.Price] = new List<Card>();
        }

        cardsByPrice[card.Price].Add(card);
      }

      int randomIndex = UnityEngine.Random.Range(0, cardsByPrice.Values.Count);
      GlobalState.Instance.PlayFirstCard(cardsByPrice.Values.ElementAt(randomIndex));

      foreach (Card card in cardsByPrice.Values.ElementAt(randomIndex))
      {
        Debug.Log($"{gameObject.name} play {card.Price} of {card.Suit}s");

        cards.Remove(card);
      }

      isThinking = false;

      return;
    }

    if (GlobalState.Instance.attackCards.Count == 0)
    {
      Dictionary<CardPrice, List<Card>> cardsByPrice = new();
      foreach (Card card in cards)
      {
        if (!cardsByPrice.TryGetValue(card.Price, out var list))
        {
          cardsByPrice[card.Price] = new List<Card>();
        }

        cardsByPrice[card.Price].Add(card);
      }

      int randomIndex = UnityEngine.Random.Range(0, cardsByPrice.Values.Count);
      GlobalState.Instance.PlayAttackCard(cardsByPrice.Values.ElementAt(randomIndex));

      foreach (Card card in cardsByPrice.Values.ElementAt(randomIndex))
      {
        Debug.Log($"{gameObject.name} play {card.Price} of {card.Suit}s");

        cards.Remove(card);
      }

      isThinking = false;

      return;
    }

    CardSuit trumpSuit = GlobalState.Instance.trumpCard.Suit;

    bool unsuccessfulDef = false;

    foreach (Card attackCard in GlobalState.Instance.attackCards)
    {
      Card defendCard = cards
        .Where(c => c.Suit == attackCard.Suit && c.Price > attackCard.Price)
        .OrderBy(c => c.Price)
        .FirstOrDefault();

      if (defendCard.Equals(default(Card)) && attackCard.Suit != trumpSuit)
      {
        defendCard = cards
          .Where(c => c.Suit == trumpSuit)
          .OrderBy(c => c.Price)
          .FirstOrDefault();
      }

      if (defendCard.Equals(default(Card)))
      {
        unsuccessfulDef = true;
        break;
      }

      GlobalState.Instance.PlayDefendCard(defendCard);
      cards.Remove(defendCard);

      Debug.Log($"{gameObject.name} play {defendCard.Price} of {defendCard.Suit}s");

      if (GlobalState.Instance.defendCards.Count == GlobalState.Instance.attackCards.Count)
      {
        break;
      }
    }

    if (unsuccessfulDef)
    {
      List<Card> takenCards = GlobalState.Instance.TakeCards();

      foreach (Card card in takenCards)
      {
        Debug.Log($"{gameObject.name} take {card.Price} of {card.Suit}s");

        cards.Add(card);
      }
    }
    else
    {
      GlobalState.Instance.BeatCards();
    }

    isThinking = false;
  }

  void OnEnable()
  {
    cards.CollectionChanged += OnHandChanged;
  }

  void OnDisable()
  {
    cards.CollectionChanged -= OnHandChanged;
  }

  void OnHandChanged(object sender, NotifyCollectionChangedEventArgs e)
  {
    switch (e.Action)
    {
      case NotifyCollectionChangedAction.Add:
        foreach (Card newCard in e.NewItems)
        {
          SpawnCard(newCard);
        }
        break;

      case NotifyCollectionChangedAction.Remove:
        foreach (Card removedCard in e.OldItems)
        {
          DeleteCard(removedCard);
        }
        break;

      case NotifyCollectionChangedAction.Reset:
        FlushCards();
        break;
    }
  }

  void SpawnCard(Card card)
  {
    spawnedCards.Add(card, Instantiate(cardPrefab, handPivot));

    spawnedCards[card].GetComponentInChildren<TextMeshPro>().text = spawnedCards[card].name = $"{card.Price} of {card.Suit}s";

    RearrangeCards();
  }

  void DeleteCard(Card card)
  {
    Destroy(spawnedCards[card]);

    spawnedCards.Remove(card);

    RearrangeCards();
  }

  void FlushCards()
  {
    foreach (var card_object in spawnedCards)
    {
      Destroy(card_object.Value);
    }
    spawnedCards.Clear();
  }

  void RearrangeCards()
  {
    Transform cardTransform;

    for (int idx = 0; idx < cards.Count; idx++)
    {
      cardTransform = spawnedCards.Values.ElementAt(idx).GetComponent<Transform>();
      cardTransform.localPosition = new Vector3(CARD_GAP * idx - CARD_GAP * (cards.Count - 1) / 2, 0.01f * idx, 0.05f * GetMiddleWeightParabola(idx, cards.Count));
      cardTransform.localRotation = Quaternion.Euler(0, CARD_ROTATION * idx - CARD_ROTATION * (cards.Count - 1) / 2, 0);
    }
  }

  float GetMiddleWeightParabola(int x, int y)
  {
    if (y <= 1) return 1f;
    float normalized = (2f * x - (y - 1)) / (y - 1);
    return 1f - (normalized * normalized);
  }
}

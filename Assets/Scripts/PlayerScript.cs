using UnityEngine;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UnityEngine.UIElements;
using System;
using UnityEngine.XR;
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


  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start()
  {

  }

  // Update is called once per frame
  void Update()
  {
    if (GlobalState.Instance.playerScripts[GlobalState.Instance.PlayerTurn] == this)
    {
      if (isThinking != true)
      {
        Debug.Log($"{gameObject.name} my turn");
        isThinking = true;

        if (GlobalState.Instance.firstTurn)
        {
          int randomIndex = UnityEngine.Random.Range(0, cards.Count);
          GlobalState.Instance.PlayCard(cards[randomIndex]);
          cards.RemoveAt(randomIndex);
          isThinking = false;
        }
      }
    }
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

    //Debug.Log($"Spawned {card.Price} of {card.Suit}s to {this.gameObject.name}");
  }

  void DeleteCard(Card card)
  {
    Destroy(spawnedCards[card]);

    spawnedCards.Remove(card);

    RearrangeCards();

    //Debug.Log($"Removed {card.Price} of {card.Suit}s from {this.gameObject.name}");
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

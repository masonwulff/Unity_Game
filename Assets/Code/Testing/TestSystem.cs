using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// A test system that allows you to create card views in the scene by pressing the space key
public class TestSystem : MonoBehaviour
{
    // Reference to the hand view where the card views will be added, and a reference to the card data that will be used to create the cards
    [SerializeField] private HandView handView;
    [SerializeField] private CardData[] cardPool;
    [SerializeField] private int rerollCost = 2;
    [SerializeField] private int handSize = 5;
    private int currentSortingOrder = 0;

    void Start()
    {
        DrawNewHand();
    }
    

    public void DrawNewHand()
    {
        if (cardPool == null || cardPool.Length == 0)
        {
            Debug.LogWarning("Card pool is empty! Cannot draw hand.", this);
            return;
        }

        for (int i = 0; i < handSize; i++)
        {
            CardData randomData = cardPool[Random.Range(0, cardPool.Length)];
            CreateCard(randomData);
        }
    }

    private void CreateCard(CardData data)
    {
        Card card = new Card(data);
        CardView cardView = CardViewCreator.Instance.CreateCardView(
            transform.position, Quaternion.identity, card
        );
        cardView.transform.SetParent(handView.transform);

        SpriteRenderer spriteRenderer = cardView.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = currentSortingOrder++;
        }
        StartCoroutine(handView.AddCard(cardView));
    }

    public void RerollHand()
    {
        if (BoardManager.Manager.playerModel.Money < rerollCost)
        {
            Debug.LogWarning("Not enough money to reroll hand!", this);
            return;
        }
        BoardManager.Manager.playerModel.LoseMoney(rerollCost);

        StartCoroutine(RerollHandCoroutine());
    }

    private IEnumerator RerollHandCoroutine()
    {
        handView.ClearHand();
        yield return null;
        currentSortingOrder = 0;
        DrawNewHand();
    }

}
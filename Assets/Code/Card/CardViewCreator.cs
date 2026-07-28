using UnityEngine;
using DG.Tweening;

// Responsible for creating and initializing card views in the player's hand.
public class CardViewCreator : Singleton<CardViewCreator>
{
    // Reference to the card view prefab that will be instantiated for each card in the player's hand
    [SerializeField] private CardView cardViewPrefab;

    // Creates a new card view at the specified position and rotation, and initializes it with the given card data
    public CardView CreateCardView(Vector3 position, Quaternion rotation, Card card)
    {
        CardView cardView = Instantiate(cardViewPrefab, position, rotation);
        cardView.transform.localScale = Vector3.zero;

        // Animate the card view scaling up from zero to its full size
        cardView.transform.DOScale(Vector3.one, 0.15f);
        cardView.Setup(card);
        return cardView;
    }
}

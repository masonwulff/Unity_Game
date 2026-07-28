using UnityEngine;
using DG.Tweening;

// Manages the display of a card view when the player hovers over a card in their hand.
public class CardViewHoverSystem : Singleton<CardViewHoverSystem>
{
    // Reference to the card view that will be shown when hovering over a card in the hand
    [SerializeField] private CardView hoverCard;

    // Shows the hover card view with the specified card data at the given position
    public void Show(Card card, Vector3 position)
    {
        hoverCard.gameObject.SetActive(true);
        hoverCard.Setup(card);
        hoverCard.transform.localPosition = position;
    }

    // Hides the hover card view when the mouse exits the card in the hand
    public void Hide()
    {
        if (hoverCard != null)
            hoverCard.gameObject.SetActive(false);
    }
}

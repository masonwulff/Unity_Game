using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Splines;
using DG.Tweening;

// Manages the display and arrangement of cards in the player's hand, using a spline to position them in a curved layout.
public class HandView : MonoBehaviour
{
    // Reference to the spline container that defines the curve along which the cards will be arranged
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] private int maxHandSize = 5;

    // List of card views currently in the player's hand
    private readonly List<CardView> cards = new();

    // Adds a new card view to the hand and updates the positions of all cards to maintain the curved layout
    public IEnumerator AddCard(CardView cardView)
    {
        // Only add the card if we have space in the hand, otherwise destroy the card view and log a warning
        if (cards.Count < maxHandSize)
        {
            cards.Add(cardView);
            yield return UpdateCardPositions(0.25f);
        }
        else
        {
            Destroy(cardView.gameObject);
        }
    }

    // Updates the positions and rotations of all card views in the hand to align them along the spline curve
    public IEnumerator UpdateCardPositions(float duration)
    {
        // Remove any null entries from the cards list before updating positions
        cards.RemoveAll(card => card == null);

        // If there are no cards in the hand, just exit the coroutine
        if (cards.Count == 0) yield break;

        // Calculate the spacing between cards based on the maximum hand size and the number of cards currently in the hand
        float cardSpacing = 1f / maxHandSize;
        float firstCardPosition = 0.5f - (cards.Count - 1) * cardSpacing / 2;
        Spline spline = splineContainer.Spline;

        // Loop through each card and calculate its target position and rotation based on the spline, then animate it to that position
        for (int i = 0; i < cards.Count; i++)
        {
            float p = firstCardPosition + i * cardSpacing;

            // Evaluate the spline to get the target position, tangent, and up vector for the card's position and rotation
            Vector3 splinePosition = splineContainer.EvaluatePosition(p);
            Vector3 tangent = splineContainer.EvaluateTangent(p);
            Vector3 up = splineContainer.EvaluateUpVector(p);
            Quaternion rotation = Quaternion.LookRotation(-up, Vector3.Cross(-up, tangent).normalized);

            // Animate the card's position and rotation to align with the spline
            cards[i].transform.DOMove(splinePosition, duration);
            cards[i].transform.DOLocalRotateQuaternion(rotation, duration);
        }

        yield return new WaitForSeconds(duration);
    }

    // Removes a card view from the hand and updates the positions of the remaining cards to maintain the curved layout
    public void RemoveCard(CardView cardView)
    {
        if (cards.Contains(cardView))
        {
            cards.Remove(cardView);
            StartCoroutine(UpdateCardPositions(0.25f));
        }
    }

    public void ClearHand()
    {
        foreach (CardView card in cards)
        {
            if (card != null)
            {
                Destroy(card.gameObject);
            }
        }
        cards.Clear();
    }
}
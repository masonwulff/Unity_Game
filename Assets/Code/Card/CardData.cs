using UnityEngine;

// Allows this object to be created from the unity editor
[CreateAssetMenu(fileName = "New Card", menuName = "Card")]
public class CardData : ScriptableObject
{
    // The image used to represent the card in the UI
    [field: SerializeField] public Sprite Image { get; private set; }

    // The prefab that will be spwaned when the card is played
    [field: SerializeField] public GameObject TowerPrefab { get; private set; }

    // The cost of playing the card
    [field: SerializeField] public int Cost { get; private set; }

}

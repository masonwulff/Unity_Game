using UnityEngine;

// Represents a card that can be played by the player. 
// Holds the data for the card and can be used to instantiate the corresponding tower prefab when played.
public class Card
{
    // Properties for the card's title, image, and cost based on the underlying CardData
    public string Title => data.name;
    public Sprite Image => data.Image;
    public int Cost => data.Cost;
    public GameObject TowerPrefab => data.TowerPrefab;
    private readonly CardData data;

    // Constructor to initialize the card with its data
    public Card(CardData cardData)
    {
        data = cardData;
    }
}


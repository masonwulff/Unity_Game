using UnityEngine;
using TMPro;

// Contorls the visual display and interaction of a card in the players hand
public class CardView : MonoBehaviour
{
    // UI references for displaying card info
    [SerializeField] private TMP_Text title;
    [SerializeField] private SpriteRenderer imageSR;
    [SerializeField] private GameObject wrapper;
    [SerializeField] private TMP_Text costText;

    // Prefab spawned when dragging
    [SerializeField] private GameObject cardPrefab;

    // State for dragging the card
    private bool isDragging = false;
    private Vector3 offset;
    private bool isPlaceable = false;
    private GameObject spawnedTower;
    [SerializeField]
    private string pathTag = "Path";
    [SerializeField]
    private string towerTag = "Tower";

    public Card Card { get; private set; }

    // Initializes the card UI with data
    public void Setup(Card card)
    {
        Card = card;
        title.text = card.Title;
        costText.text = card.Cost.ToString();

        // Cache the prefab from the card data for spawning when dragging
        if (imageSR != null)
            imageSR.sprite = card.Image;
        else
            Debug.LogError("Card Image SR not assigned!", this);
    }

    // Show hover info when mouse enters, hide when it exits
    void OnMouseEnter()
    {
        transform.SetAsLastSibling();
        wrapper.SetActive(false);

        // Show the hover system with the card's info
        Vector3 position = new(transform.position.x, transform.position.y + 2, transform.position.z);
        CardViewHoverSystem.Instance.Show(Card, position);
    }

    // Reset state when mouse exits
    void OnMouseExit()
    {
        wrapper.SetActive(true);
        CardViewHoverSystem.Instance.Hide();
    }

    // Start dragging the card and spawn the tower prefab when mouse is pressed down
    void OnMouseDown()
    {
        // Check if the player has enough money to play the card
        if (BoardManager.Manager.playerModel.Money < Card.Cost)
        {
            Debug.Log("Not enough coins to play this card!");
            return;
        }

        // Calculate the offset between the mouse position and the card's position
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        offset = transform.position - mouseWorld;

        if (Card.TowerPrefab == null)
        {
            Debug.LogError("Card does not have a tower prefab assigned!", this);
            return;
        }

        // Spawn the tower prefab at the mouse position
        spawnedTower = Instantiate(Card.TowerPrefab, mouseWorld, Quaternion.identity);

        // Disable the tower's functionality while dragging
        var tower = spawnedTower.GetComponent<TowerController>();
        if (tower != null)
            tower.enabled = false;

        isDragging = true;
    }

    // When the mouse button is released, check if the tower can be placed and either place it or destroy it
    void OnMouseUp()
    {
        isDragging = false;

        // If the tower was not spawned successfully, just return
        if (spawnedTower == null) return;

        // Check if the tower can be placed at the current location
        if (CanPlaceTower() == true)
        {
            var tower = spawnedTower.GetComponent<TowerController>();
            if (tower != null)
                tower.enabled = true;
            
            // Deduct the cost of the card from the player's money
            BoardManager.Manager.playerModel.LoseMoney(Card.Cost);

            // Remove the card from the player's hand and destroy the card view
            FindObjectOfType<HandView>().RemoveCard(this);
            Destroy(gameObject);
        }

        // If the tower cannot be placed, destroy the spawned tower
        else
        {
            Destroy(spawnedTower);
        }
    }

    // Tower placement logic 
    bool CanPlaceTower()
    {
        Vector2 position = spawnedTower.transform.position;
        float radius = 0.5f;

        Collider2D[] hits = Physics2D.OverlapCircleAll(position, radius);

        foreach (var hit in hits)
        {
            if (hit.gameObject != spawnedTower)
            {
                if (hit.CompareTag(towerTag) || hit.CompareTag(pathTag))
                {
                    return false;
                }
            }
        }

        return true;
    }
    
    // Update the position of the spawned tower to follow the mouse while dragging
    void Update()
    {
        // If we're dragging and the tower is spawned, update its position to follow the mouse
        if (isDragging && spawnedTower != null)
        {
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0;

            spawnedTower.transform.position = mouseWorld + offset;
            bool canPlace = CanPlaceTower();
            var sr = spawnedTower.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = canPlace ? Color.white : Color.red;
        }
    }
}
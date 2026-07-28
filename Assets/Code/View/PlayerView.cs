using TMPro;
using UnityEngine;

public class PlayerView : MonoBehaviour, IObserver<PlayerModel>
{
    public TextMeshProUGUI TextArea;

    public bool trackingHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BoardManager.Manager.playerModel.Register(this);
    }

    public void Notify(PlayerModel model)
    {
        //to know if the controller is controlling the health
        if (trackingHealth)
        {
            TextArea.text = $"{BoardManager.Manager.playerModel.Health}";
        }
        // to know if the controller is controlling the money
        else
        {
            TextArea.text = $"{BoardManager.Manager.playerModel.Money}";
        }
    }
}

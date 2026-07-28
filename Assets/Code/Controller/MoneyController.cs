using UnityEngine;
using System.Collections;

public class MoneyController : MonoBehaviour
{
    public SpriteRenderer sprite;
    void OnMouseEnter()
    {
        //If your mouse hovers over the GameObject with the script attached, output this message
        BoardManager.Manager.playerModel.GainMoney(1);
        sprite.enabled = false;
        Destroy(gameObject);
    } 
}

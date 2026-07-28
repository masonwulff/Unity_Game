using System;
using UnityEngine;

//this is manage the player's health and money
public class PlayerModel : IObservable<PlayerModel>
{
    public AudioSource MoneyAudio;

    public int Health = 10;

    public int Money = 15;

    public int MaxHealth = 15;

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
        NotifyAll();
    }

    public void Heal(int amount)
    {
        Health += amount;
        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
        NotifyAll();
    }

    public void GainMoney(int amount)
    {
        Money += amount;
        MoneyAudio.Play();
        NotifyAll();
    }

    public void LoseMoney(int amount)
    {
        Money -= amount;
        if (Money < 0)
        {
            Money = 0;
        }
        NotifyAll();
    }

    public override PlayerModel GetObserved()
    {
        return this;
    }
}

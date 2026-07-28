using System;
using UnityEngine;

public class TowerModel : ICombatable
{
    public TowerController currentTower;

    public float XLoc { get; set; }
    public float YLoc { get; set; }

    public enum RangedTypes
    {
        Single,
        Multi,
        Burst,
        Surround,
    }

    public enum CombatableTypes
    {
        Melee,
        Ranged,
        Magic,
    }

    public float Health;
    public float MaxHealth;

    public float Damage;
    public float AttackRange;
    public float AttackSpeed;
    public int sell;
    public int upgrade;
    public MagicController Magic;
    public CombatableTypes CombatableType { get; set; }
    public RangedTypes RangedType {get; set; }

    public TowerModel(
        float maxHealth,
        float damage,
        float attackRange,
        float attackSpeed,
        CombatableTypes combatableType,
        RangedTypes rangedType
    )
    {
        XLoc = 0;
        YLoc = 0;
        Health = maxHealth;
        MaxHealth = maxHealth;
        Damage = damage;
        AttackRange = attackRange;
        AttackSpeed = attackSpeed;
        CombatableType = combatableType;
        RangedType = rangedType;
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void ChangeAttack(float attack)
    {
        Damage += attack;
    }

    public void ChangeMaxHealth(float maxHealth)
    {
        MaxHealth += maxHealth;
    }

    public void ChangeSpeed(float speed)
    {
        // not implemented since towers don't move, but could be used for attack animation speed or something
    }

    public void ChangeAttackSpeed(float attackSpeed)
    {
        AttackSpeed += attackSpeed;
    }

    public void ChangeAttackRange(float attackRange)
    {
        AttackRange += attackRange;
    }

    public void Heal(float amount)
    {
        Health += amount;
        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    public Vector2 Vector()
    {
        return new Vector2(XLoc, YLoc);
    }
}

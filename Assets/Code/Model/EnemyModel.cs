using UnityEngine;
using UnityEngine.Rendering;

/**
This class will 'track' or maintain the location of a character in the game
*/
public class EnemyModel : ICombatable
{
    public float XLoc { get; set; } // use ints instead if grid
    public float YLoc { get; set; }

    public float Health;
    public float MaxHealth;
    public float Damage;
    public float AttackRange;
    public float AttackSpeed;
    public float Speed;


    public enum CombatableTypes
    {
        Melee,
        Ranged,
        Magic
    }

    public CombatableTypes CombatType { get; set; }

    public EnemyModel(float maxHealth, float damage, float attackRange, float attackSpeed, float speed, CombatableTypes combatType)
    {
        XLoc = 0;
        YLoc = 0;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Damage = damage;
        AttackRange = attackRange;
        AttackSpeed = attackSpeed;
        Speed = speed;
        CombatType = combatType;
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
        Speed += speed;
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

    public void Attack(ICombatable target)
    {
        target.TakeDamage(Damage);
    }

    public Vector2 Vector()
    {
        return new Vector2(XLoc, YLoc);
    }

    public float DistanceToObject(EnemyModel other)
    {
        return DistanceToObject(other.Vector());
    }

    public float DistanceToObject(Vector2 other)
    {
        return Vector2.Distance(Vector(), other);
    }
}

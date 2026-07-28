using System;
using System.Collections.Generic;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Rat : MonoBehaviour, ICombatable
{
    private const int UP = 0;
    private const int RIGHT = 1;

    private const int DOWN = 2;

    private const int LEFT = 3;
    public List<GameObject> Waypoints;
    private int currentWaypoint = 0;

    public Rigidbody2D RigidBody;

    public SpriteRenderer Sprite;

    private float lastWaypointSwitchTime;

    public float Speed;

    public MoneyController Money;

    public Animator Animations;

    public List<bool> flags = new List<bool> { false, false, false, false };

    public EnemyModel EnemyModel { get; set; }

    public float MaxHealth;
    public float Damage;
    public float AttackRange;
    public float AttackSpeed;

    public float DropPercent = 0.8f;

    public void Start()
    {
        lastWaypointSwitchTime = Time.time;
        EnemyModel = new EnemyModel(MaxHealth, Damage, AttackRange, AttackSpeed, Speed, EnemyModel.CombatableTypes.Melee);
    }

    private void Update()
    {
        EnemyModel.XLoc = RigidBody.position.x;
        EnemyModel.YLoc = RigidBody.position.y;

        if (EnemyModel.Health <= 0)
        {
            if (BoardManager.Manager.RandomFlip(DropPercent))
            {
                Vector2 spawnPosition = new Vector2(transform.position.x, transform.position.y);
                // spawn multiple coins
                Instantiate(Money, spawnPosition, Quaternion.identity);
                Instantiate(Money, spawnPosition, Quaternion.identity);
                Instantiate(Money, spawnPosition, Quaternion.identity);
                Instantiate(Money, spawnPosition, Quaternion.identity);
            }
            Destroy(gameObject);
            return;
        }

        Vector2 endPosition = Waypoints[currentWaypoint + 1].transform.position;    
        Vector2 currentPosition = transform.position;

        direction(currentPosition, endPosition);
        // to play the correct animation
        playAnimaiton();

        // logic to move the enemy
        transform.position = Vector2.MoveTowards(transform.position, endPosition, EnemyModel.Speed * Time.deltaTime);


        // when the enemy reaches the end
        if (gameObject.transform.position.Equals(endPosition))
        {
            if (currentWaypoint < Waypoints.Count - 2)
            {
                currentWaypoint++;
                lastWaypointSwitchTime = Time.time;
            }
            // take money from the player if the enemy reached the end
            else
            {
                //TODO remove the enemy from the board manager
                BoardManager.Manager.EnemyStealMoney(5);
                Destroy(gameObject);
            }
        }
    }

    private void direction(Vector2 startPostion, Vector2 endPosition)
    {
        SetAllFlagsFalse();
        if (Math.Abs(startPostion.x - endPosition.x) > Math.Abs(startPostion.y - endPosition.y))
        {
            if (startPostion.x - endPosition.x > 0)
            {
                flags[LEFT] = true;
            }
            else
            {
                flags[RIGHT] = true;
            }
        }
        else
        {
            if (startPostion.y - endPosition.y > 0)
            {
                flags[DOWN] = true;
            }
            else
            {
                flags[UP] = true;
            }
        }
        foreach (bool flag in flags) { }
    }

    private void playAnimaiton()
    {
        if (flags[RIGHT])
        {
            Debug.Log("rat go right");
            Animations.SetBool("Right", true);
            Animations.SetBool("Left", false);
            Animations.SetBool("Down", false);
            Animations.SetBool("Up", false);
        }
        else if (flags[LEFT])
        {
            Debug.Log("rat go left");
            Animations.SetBool("Right", false);
            Animations.SetBool("Left", true);
            Animations.SetBool("Down", false);
            Animations.SetBool("Up", false);
        }
        else if (flags[UP])
        {
            Animations.SetBool("Right", false);
            Animations.SetBool("Left", false);
            Animations.SetBool("Down", false);
            Animations.SetBool("Up", true);
        }
        else if (flags[DOWN])
        {
            Debug.Log("rat go down");
            Animations.SetBool("Right", false);
            Animations.SetBool("Left", false);
            Animations.SetBool("Down", true);
            Animations.SetBool("Up", false);
        }
    }

    public void SetAllFlagsFalse()
    {
        for (int i = 0; i < flags.Count; i++)
        {
            flags[i] = false;
        }
    }

    public void TakeDamage(float damage)
    {
        Debug.Log("Rat please loose health");
        EnemyModel.TakeDamage(damage);
        StartCoroutine(changeColor());
   }

    public void Heal(float amount)
    {
        EnemyModel.Heal(amount);
    }

    public void ChangeAttack(float damage)
    {
        if (EnemyModel != null)
        {
            EnemyModel.Damage = damage;
        }
    }


    public void ChangeAttackRange(float range)
    {
        if (EnemyModel != null)
        {
            EnemyModel.AttackRange = range;
        }
    }

    public void ChangeAttackSpeed(float attackSpeed)
    {        
        if (EnemyModel != null)
        {
            EnemyModel.AttackSpeed = attackSpeed;
        }
    }

    public void ChangeMaxHealth(float maxHealth)
    {
        if (EnemyModel != null)
        {
            EnemyModel.MaxHealth = maxHealth;
        }
    }

    public void ChangeSpeed(float speed)
    {
        Debug.Log("Changing speed to " + speed);
        EnemyModel.Speed += speed;
        if (EnemyModel.Speed <= 0)
        {
            EnemyModel.Speed = 1;
        }
    }
    private IEnumerator changeColor()
    {
        Sprite.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        Sprite.color = Color.white;
    }
}

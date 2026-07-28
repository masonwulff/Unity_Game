using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyWaypointController : MonoBehaviour, ICombatable
{
    private const int UP = 0;
    private const int RIGHT = 1;

    private const int DOWN = 2;

    private const int LEFT = 3;

    public List<GameObject> Waypoints;
    private int currentWaypoint = 0;

    public Rigidbody2D RigidBody;

    private float lastWaypointSwitchTime;

    public GameTimer AttackCoolDown;

    public ProjectileController Projectile;

    public MagicController Magic;

    public EnemyModel.CombatableTypes CombatType;

    public SpriteRenderer Sprite;

    public MoneyController Money;

    public Animator Animations;

    public List<bool> flags = new List<bool> { false, false, false, false };

    public EnemyModel EnemyModel { get; set; }

    public float MaxHealth;
    public float Damage;
    public float AttackRange;
    public float AttackSpeed;
    public float Speed;
    public bool isBoss;
    public int TakePlayerHealth = 1;
    public float DropPercent = 0.5f;

    public void Start()
    {
        lastWaypointSwitchTime = Time.time;
        EnemyModel = new EnemyModel(MaxHealth, Damage, AttackRange, AttackSpeed, Speed, CombatType);
        AttackCoolDown.Duration = AttackSpeed;
    }

    private void Update()
    {
        EnemyModel.XLoc = RigidBody.position.x;
        EnemyModel.YLoc = RigidBody.position.y;

        if (EnemyModel.Health <= 0)
        {
            // drop coins and destroy gameObject
            handleDeath();
            return;
        }

        // manage waypoint and direction
        handleMovement();

        // to find which enemy are near it
        FindTargets();
    }

    private void handleMovement()
    {
        Vector2 endPosition = Waypoints[currentWaypoint + 1].transform.position;
        Vector2 currentPosition = transform.position;

        direction(currentPosition, endPosition);
        // to play the correct animation
        playAnimation();

        transform.position = Vector2.MoveTowards(
            transform.position,
            endPosition,
            EnemyModel.Speed * Time.deltaTime
        );

        // when the enemy reaches the end
        if (Vector2.Distance(transform.position, endPosition) < 0.1f)
        {
            // go to the next waypoint
            if (currentWaypoint < Waypoints.Count - 2)
            {
                currentWaypoint++;
                lastWaypointSwitchTime = Time.time;
            }
            // damage the player if the enemy reached the end
            else
            {
                BoardManager.Manager.EnemyEnterTower(TakePlayerHealth);
                Destroy(gameObject);
            }
        }
    }

    private void handleDeath()
    {
        if (BoardManager.Manager.RandomFlip(DropPercent))
        {
            // to get the location of the coin to spawn
            Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y, 0f);

            if (isBoss)
            {
                // to spawn the coins
                Instantiate(Money, spawnPosition, Quaternion.identity);
                Instantiate(Money, spawnPosition, Quaternion.identity);
                Instantiate(Money, spawnPosition, Quaternion.identity);
                Instantiate(Money, spawnPosition, Quaternion.identity);
                Instantiate(Money, spawnPosition, Quaternion.identity);
            }
            else
            {
                // to spawn the coins
                Instantiate(Money, spawnPosition, Quaternion.identity);
            }
        }

        Destroy(gameObject);
    }
    // to know which direction the enemy is facing
    private void direction(Vector2 startPostion, Vector2 endPosition)
    {
        SetAllFlagsFalse();
        // to help with direction the enemy is heading towards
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

    private void playAnimation()
    {
        if (flags[RIGHT])
        {
            Animations.SetBool("Right", true);
            Animations.SetBool("Left", false);
            Animations.SetBool("Down", false);
            Animations.SetBool("Up", false);
        }
        else if (flags[LEFT])
        {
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
            Animations.SetBool("Right", false);
            Animations.SetBool("Left", false);
            Animations.SetBool("Down", true);
            Animations.SetBool("Up", false);
        }
    }

    private void FindTargets()
    {
        // find the tower around the area for it
        var targets = Physics2D.OverlapCircleAll(EnemyModel.Vector(), AttackRange);
        GameObject closest = null;
        float distance = AttackRange + 1;
        // finding the closest tower
        foreach (var obj in targets)
        {
            if (obj.CompareTag("Tower"))
            {
                float enemyDist = EnemyModel.DistanceToObject(obj.transform.position);
                if (enemyDist < distance)
                {
                    closest = obj.gameObject;
                    distance = enemyDist;
                }
            }
        }
        // when there is a tower near the enemy, the enemy should attack
        if (closest != null && AttackCoolDown.Ready)
        {
            // choose attack based on combat and damage type
            SelectAttack(closest);
            // cooldown for attacking
            AttackCoolDown.StartTimer();
        }
    }

    private void SelectAttack(GameObject closest)
    {
        
        if (EnemyModel.CombatType == EnemyModel.CombatableTypes.Ranged)
        {
            // currently only one kind of ranged enemy, so just instantiate projectile and fire
            int randomNumber = 0;
            if (isBoss)
            {
                randomNumber = UnityEngine.Random.Range(0, 10);
            }
            ProjectileController Proj = Instantiate<ProjectileController>(
                Projectile,
                EnemyModel.Vector(),
                quaternion.identity
            );
            Proj.Init(
                EnemyModel.Vector(),
                closest.transform.position,
                Damage,
                AttackRange,
                randomNumber
            );
        }
        if (EnemyModel.CombatType == EnemyModel.CombatableTypes.Magic)
        {
            // the magic type is attached to the magic attack, so just pass it in and fire
            Magic.gameObject.transform.position = EnemyModel.Vector();
            var magic = Instantiate<MagicController>(Magic);
            magic.Init(
                EnemyModel.Vector(),
                closest.transform.position,
                "Tower",
                Magic.MagicType,
                Magic.StatusEffect,
                1
            );
        }

        var nearbyEntities = Physics2D.OverlapCircleAll(EnemyModel.Vector(), .1f);
        // if a tower is placed in the path, kill it
        for (int i = 0; i < nearbyEntities.Length; i++)
        {
            if (nearbyEntities[i].CompareTag("Tower"))
            {
                var tower = nearbyEntities[i].GetComponent<TowerController>();
                if (tower != null)
                {
                    tower.TakeDamage(100);
                }
                break;
            }
        }
    }

    public void SetAllFlagsFalse()
    {
        for (int i = 0; i < flags.Count; i++)
        {
            flags[i] = false;
        }
    }

    public void Attack(TowerModel tower)
    {
        EnemyModel.Attack(tower);
    }

    public void TakeDamage(float damage)
    {
        EnemyModel.TakeDamage(damage);
        // red flicker effect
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
            EnemyModel.Damage += damage;
        }
    }

    public void ChangeAttackRange(float range)
    {
        if (EnemyModel != null)
        {
            EnemyModel.AttackRange += range;
        }
    }

    public void ChangeAttackSpeed(float attackSpeed)
    {
        if (EnemyModel != null)
        {
            EnemyModel.AttackSpeed += attackSpeed;
        }
    }

    public void ChangeMaxHealth(float maxHealth)
    {
        if (EnemyModel != null)
        {
            EnemyModel.MaxHealth += maxHealth;
        }
    }

    public void ChangeSpeed(float speed)
    {
        // reduce sped but have a minimum so things don't get frozen
        if (EnemyModel != null)
        {
            EnemyModel.Speed += speed;
            if (EnemyModel.Speed <= 0)
            {
                EnemyModel.Speed = 1;
            }
        }
    }

    private IEnumerator changeColor()
    {
        Sprite.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        Sprite.color = Color.white;
    }
}

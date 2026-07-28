using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using EnemyController = EnemyWaypointController;

public class TowerController : MonoBehaviour, ICombatable
{
    public Rigidbody2D Body;
    public SpriteRenderer Sprite;
    public Animator Animations;
    public TowerModel TowerModel { get; set; }
    public GameTimer AttackCooldown;
    public float MaxHealth;

    public int cellWidth;
    public float Damage;
    public float AttackRange;
    public float AttackSpeed;
    public int sellValue;
    public int upgradeCost;
    public ProjectileController Projectile;
    public MagicController Magic;
    public MagicModel.StatusEffects Effect;
    public MagicModel.MagicTypes Type;
    public TowerModel.RangedTypes RangedType;
    public TowerModel.CombatableTypes CombatType;
    public static TowerController SelectedTower;
    public bool isAttacking = false;
    private bool isRange;
    private bool isClicked = false;
    public float EffectSize;
    public GameObject RangeIndicator;
    public float placementRadius = 0.5f;
    public LayerMask towerLayer;

    private void Start()
    {
        TowerModel = new TowerModel(
            MaxHealth,
            Damage,
            AttackRange,
            AttackSpeed,
            CombatType,
            RangedType
        );
        EffectSize = 1.0f;
        AttackCooldown.Duration = AttackSpeed;
        RangeIndicator.transform.localScale = new Vector3(AttackRange * 2, AttackRange * 2, 1);
        RangeIndicator.SetActive(false);
    }

    private void Update()
    {
        TowerModel.XLoc = Body.position.x;
        TowerModel.YLoc = Body.position.y;

        CheckForAttack();
        HandleDeselect();
    }

    public void CheckForAttack()
    {
        var enemy = findEnemyInRange();
        // if enemy exists and attack cooldown is ready, attack
        if (enemy != null && AttackCooldown != null && AttackCooldown.Ready)
        {
            selectAttack(enemy);
        }
    }

    private void selectAttack(GameObject enemy)
    {
        switch (TowerModel.CombatableType)
        {
            case TowerModel.CombatableTypes.Melee:
                // this trigger calls the attack method, which checks to see if there is still an enemy in range and damages them
                Animations.SetTrigger("attacktrigger");
                AttackCooldown.StartTimer();
                break;
            case TowerModel.CombatableTypes.Ranged:
                // instantiate projectile and set its target to be the enemy's location
                selectRangedAttack(enemy);
                break;
            case TowerModel.CombatableTypes.Magic:
                // instantiate magic and set its target to the enemy's location
                selectMagicAttack(enemy);
                break;
        }
    }

    private void selectRangedAttack(GameObject enemy)
    {
        switch (TowerModel.RangedType)
        {
            case TowerModel.RangedTypes.Single:
                instatiateProjectile(enemy.transform.position);
                break;
            case TowerModel.RangedTypes.Multi:
                // makes a fake target left and right to naturally change direction and angle
                instatiateProjectile(enemy.transform.position);

                var enemyPosLeft = enemy.transform.position;
                enemyPosLeft.x -= 3f;
                instatiateProjectile(enemyPosLeft);

                var enemyPosRight = enemy.transform.position;
                enemyPosRight.x += 3f;
                instatiateProjectile(enemyPosRight);
                break;
            case TowerModel.RangedTypes.Surround:
                // spawn a bunch of projectiles to form a circle of directions
                Vector2[] Locations = new Vector2[]
                {
                    Vector2.up,
                    Vector2.down,
                    Vector2.left,
                    Vector2.right,
                    (Vector2.up + Vector2.right).normalized,
                    (Vector2.up + Vector2.right / 2).normalized,
                    (Vector2.up + Vector2.left).normalized,
                    (Vector2.up + Vector2.left / 2).normalized,
                    (Vector2.down + Vector2.right).normalized,
                    (Vector2.down + Vector2.right / 2).normalized,
                    (Vector2.down + Vector2.left).normalized,
                    (Vector2.down + Vector2.left / 2).normalized,
                };

                foreach (Vector2 direction in Locations)
                {
                    Vector2 target = TowerModel.Vector() + direction;
                    instatiateProjectile(target);
                }
                break;
        }
        AttackCooldown.StartTimer();
    }

    private void instatiateProjectile(Vector2 target)
    {
        var proj = Instantiate<ProjectileController>(Projectile);
        proj.Init(TowerModel.Vector(), target, Damage, AttackRange);
    }

    private void selectMagicAttack(GameObject enemy)
    {
        Magic.gameObject.transform.position = TowerModel.Vector();
        var magic = Instantiate<MagicController>(Magic);
        magic.Init(
            TowerModel.Vector(),
            enemy.transform.position,
            "Enemy",
            Type,
            Effect,
            EffectSize
        );
        magic.Target = enemy.transform.position;
        Animations.SetTrigger("AttackTrigger");
        AttackCooldown.StartTimer();
    }

    private GameObject findEnemyInRange()
    {
        GameObject enemy = null;
        var hits = Physics2D.OverlapCircleAll(TowerModel.Vector(), AttackRange);

        foreach (var obj in hits)
        {
            if (obj.CompareTag("Enemy"))
            {
                enemy = obj.gameObject;
            }
        }

        return enemy;
    }

    public void ChangeAttack(float damage)
    {
        if (TowerModel != null)
        {
            TowerModel.Damage += damage;
        }
    }

    public void ChangeAttackRange(float range)
    {
        if (TowerModel != null)
        {
            TowerModel.AttackRange += range;
        }
    }

    public void ChangeAttackSpeed(float attackSpeed)
    {
        if (TowerModel != null)
        {
            TowerModel.AttackSpeed += attackSpeed;
        }
    }

    public void ChangeMaxHealth(float maxHealth)
    {
        if (TowerModel != null)
        {
            TowerModel.MaxHealth += maxHealth;
        }
    }

    public void ChangeSpeed(float speed)
    {
        // not implemented for towers
    }

    public void Attack()
    {
        // check if there is still an enemy in range after the animation plays
        var enemy = findEnemyInRange();
        if (enemy != null)
        {
            var enemyInterface = enemy.GetComponent<ICombatable>();
            enemyInterface.TakeDamage(TowerModel.Damage);
        }
    }

    public void TakeDamage(float damage)
    {
        if (TowerModel != null)
        {
            TowerModel.TakeDamage(damage);
            StartCoroutine(changeColor());
            if (TowerModel.Health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    public void Heal(float heal)
    {
        TowerModel.Heal(heal);
    }

    public void OnMouseDown()
    {
        if (SelectedTower == this)
        {
            Deselect();
            SelectedTower = null;
            return;
        }

        if (SelectedTower != null)
        {
            SelectedTower.Deselect();
        }

        SelectedTower = this;
        Select();
    }

    public void Upgrade()
    {
        RangeIndicator.transform.localScale = new Vector2(AttackRange * 2, AttackRange * 2);

        // in an ideal world, we have each tower have a "branching" upgrade path unique to each one
        // in the actual world, we have an abusable system that allows towers to melt enemies
        if (CombatType == TowerModel.CombatableTypes.Melee)
        {
            Damage = (float)Math.Round(Damage * 1.03f, 1);
            AttackRange = (float)Math.Round(AttackRange * 1.005f, 1);
            AttackSpeed = (float)Math.Round(AttackSpeed - 0.15f, 1);
        }
        else if (CombatType == TowerModel.CombatableTypes.Ranged)
        {
            Damage = (float)Math.Round(Damage * 1.02f, 1);
            AttackRange = (float)Math.Round(AttackRange * 1.015f, 1);
            AttackSpeed = (float)Math.Round(AttackSpeed - 0.15f, 1);
        }
        else if (CombatType == TowerModel.CombatableTypes.Magic)
        {
            Damage = (float)Math.Round(Damage * 1.025f, 1);
            AttackRange = (float)Math.Round(AttackRange * 1.01f, 1);
            AttackSpeed = (float)Math.Round(AttackSpeed - 0.15f, 1);
            EffectSize += 0.2f;
        }
        // attack speed cannot get faster than .5f for balancing reasons
        if (AttackSpeed <= .5f)
        {
            AttackSpeed = .5f;
        }
        AttackCooldown.Duration = AttackSpeed;
    }

    private IEnumerator changeColor()
    {
        Sprite.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        Sprite.color = Color.white;
    }

    private void HandleDeselect()
    {
        if (SelectedTower == this && Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(mouseWorld);

            if (hit == null || hit.gameObject != gameObject)
            {
                SelectedTower = null;
                Deselect();
            }
        }
    }

    private void Select()
    {
        isClicked = true;
        Sprite.color = Color.grey;
        RangeIndicator.SetActive(true);
        UpgradePanel.Instance.OpenPanel(this);
    }

    private void Deselect()
    {
        isClicked = false;
        Sprite.color = Color.white;
        RangeIndicator.SetActive(false);
        UpgradePanel.Instance.ClosePanel();
    }

}

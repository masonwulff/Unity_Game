using System;
using Unity.Properties;
// using UnityEditor.U2D.Aseprite;
using UnityEngine;
using TMPro;

public class ProjectileController : MonoBehaviour
{
    public Rigidbody2D Body;

    public Vector2 Movement;

    public Vector2 Target;

    public float Speed;

    public float Damage;

    public string thrower;

    public string ThrownAt;

    public SpriteRenderer spriteRenderer;

    public TextMeshPro numberText;

    private Vector2 moveDirection;

    public Sprite[] SpriteList;

    public ProjectileModel projectileModel { get; set; }
    public float Range;

    public void Init(Vector2 vec, Vector2 target, float damage, float range, int number = 0)
    {
        // initialize projectile model and set its starting position to be launched from
        projectileModel = new ProjectileModel(vec);
        Target = target;

        Body.position = vec;
        Damage = damage;
        Range = range;

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = SpriteList[number];
            Damage = (float)number / 2;
        }

        // calculate movement direction
        moveDirection = (Target - vec).normalized;

        // get angle of the normalized target direction from 0,0 and convert it to degrees from radians
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;

        // rotate projectile to face movement direction
        // this is currently hardcoded to be -45 degrees because of the knife sprite, but we will fix it later
        Body.MoveRotation(angle - 45);
    }

    // Update is called once per frame
    void Update()
    {
        const float CLOSE = .1f;
        projectileModel.SetPosition(transform.position);

        // if the projectile is close enough to the target or has traveled far enough from its starting position, destroy it
        if (
            projectileModel.DistanceToObject(Target) < CLOSE
            || projectileModel.DistanceToObject(projectileModel.StartPosition) > Range
        )
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        Body.linearVelocity = moveDirection * Speed;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        // if the projectile collides with the object it is supposed to damage, damage it and destroy the projectile
        if (collision.CompareTag(ThrownAt))
        {
            var attackable = collision.GetComponent<ICombatable>();

            if (attackable != null)
            {
                attackable.TakeDamage(Damage);
            }
            Destroy(gameObject);

        }
    }
}

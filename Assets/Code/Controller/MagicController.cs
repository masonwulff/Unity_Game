using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;

public class MagicController : MonoBehaviour
{
    public Rigidbody2D Body;

    public GameTimer AttackCooldown;

    public SpriteRenderer SpriteRenderer;

    public Vector2 Movement;

    public Animator Animations;

    public Vector2 Target;

    public float Speed;

    public float Damage;

    public float Range { get; set; }

    public float Duration;

    public float Radius;

    public string ThrownAt;

    public bool IsTriggered = false;

    private bool reachedTarget = false;

    private float closestDistance;

    private Vector2 moveDirection;

    public MagicModel magicModel { get; set; }
    
    public MagicModel.MagicTypes MagicType;

    public MagicModel.StatusEffects StatusEffect;

    public float EffectSize = 1;
    public float StatusEffectDuration = .5f;


    public void Init(Vector2 vec, Vector2 target, string targetTag, MagicModel.MagicTypes magicType, MagicModel.StatusEffects statusEffect, float effectSize) 
    {
        // initialize magic model and set its starting position to be launched from
        magicModel = new MagicModel(vec);
        MagicType = magicType;
        Target = target;
        ThrownAt = targetTag;
        StatusEffect = statusEffect;
        EffectSize = effectSize;
        Body.position = vec;
        SpriteRenderer = GetComponent<SpriteRenderer>();
        Radius = effectSize;

        handleMovement(vec);
    }

    void handleMovement(Vector2 vec)
    {
        // calculate movement direction
        moveDirection = (Target - vec).normalized;

        closestDistance = magicModel.DistanceToObject(
            magicModel.DirectionOfObject(Target).normalized
        );

        // get angle of the normalized target direction from 0,0 and convert it to degrees from radians
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;

        // rotate magic to face movement direction
        Body.MoveRotation(angle);
        Debug.Log("Magic initialized with target: " + Target);
    }
    // Update is called once per frame
    void Update()
    {
        const float CLOSE = .2f;
        magicModel.SetPosition(transform.position);
        if (
            magicModel.DistanceToObject(magicModel.DirectionOfObject(Target).normalized)
            < closestDistance
        )
        {
            closestDistance = magicModel.DistanceToObject(
                magicModel.DirectionOfObject(Target).normalized
            );
        }

        if (!reachedTarget)
        {
            Body.linearVelocity = moveDirection * Speed;
        }
        else
        {
            Body.linearVelocity = Vector2.zero;
        }

        // if the magic is close enough to the target or has traveled far enough from its starting position, "drop" it
        if (
            (
                magicModel.DistanceToObject(Target) < CLOSE
                || magicModel.DistanceToObject(magicModel.DirectionOfObject(Target).normalized)
                    > closestDistance + 2f
            ) && !IsTriggered
        )
        {
            reachedTarget = true;
            IsTriggered = true;
            TriggerEffect();
        }

        if (IsTriggered)
        {                
            // change opacity to pulse
            pulseEffect();
        }
    }

    void pulseEffect()
    {
        float alpha = Mathf.PingPong(Time.time * .5f, .5f - .2f) + .2f;
        transform.localScale = new Vector2(EffectSize * 2, EffectSize * 2);
        Color c = SpriteRenderer.color;
        c.a = alpha;
        SpriteRenderer.color = c;
        AttackCooldown.StartTimer();
    }

    public void ApplyDamage()
    {
        // damage all enemies in radius
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, Radius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag(ThrownAt))
            {
                var attackable = hitCollider.GetComponent<ICombatable>();

                if (attackable != null)
                {
                    attackable.TakeDamage(Damage);
                }
            }
        }
    }

    public Collider2D[] ApplyStatusEffect()
    {
        Collider2D[] toAffect = Physics2D.OverlapCircleAll(transform.position, Radius)
            .Where(hitCollider => hitCollider.CompareTag(ThrownAt))
            .ToArray();

        // apply the appropriate effect to all enemies within the region
        foreach (var hitCollider in toAffect)
        {
            // add "damage" to each affect stat
            var obj = hitCollider.gameObject;
            var attackable = obj.GetComponent<ICombatable>(); 
            if (attackable != null)
            {
                switch (StatusEffect)
                {
                    case MagicModel.StatusEffects.Speed:
                        attackable.ChangeSpeed(Damage);
                        break;
                    case MagicModel.StatusEffects.Range:
                        attackable.ChangeAttackRange(Damage);
                        break;
                    case MagicModel.StatusEffects.AttackSpeed:
                        attackable.ChangeAttackSpeed(Damage);
                        break;
                    case MagicModel.StatusEffects.Damage:
                        attackable.ChangeAttack(Damage);
                        break;
                }
            }
        }
        
        // return affected enemies to reverse the effect later
        return toAffect;
    }

    public void reverseStatusEffect(Collider2D[] affected)
    {
        // subtract the "damage" from each enemy's affected stat
        foreach (var hitCollider in affected)
        {
            if (hitCollider != null)
            {
                var attackable = hitCollider.GetComponent<ICombatable>();
                switch (StatusEffect)
                {
                    case MagicModel.StatusEffects.Speed:
                        attackable.ChangeSpeed(-Damage);
                        break;
                    case MagicModel.StatusEffects.Range:
                        attackable.ChangeAttackRange(-Damage);
                        break;
                    case MagicModel.StatusEffects.AttackSpeed:
                        attackable.ChangeAttackSpeed(-Damage);
                        break;
                    case MagicModel.StatusEffects.Damage:
                        attackable.ChangeAttack(-Damage);
                        break;
                }
            }
        }
    }

    IEnumerator LoopEverySecond(float duration)
    {
        float elapsed = 0f;        

        while (elapsed < duration)
        {
            Collider2D[] affected = new Collider2D[0];
            switch (MagicType)
            {
                case MagicModel.MagicTypes.Status:
                    affected = ApplyStatusEffect();
                    break;

                case MagicModel.MagicTypes.Damage:
                    ApplyDamage();
                    break;
            }

            // Wait for 1 second before the next iteration
            yield return new WaitForSeconds(StatusEffectDuration);
            
            // if magic type is status, reset each affected's stats if they have left the region
            if (MagicType == MagicModel.MagicTypes.Status)
            {
                Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, Radius);
                var currentlyAffected = hitColliders.Where(hitCollider => hitCollider.CompareTag(ThrownAt)).ToArray();

                var noLongerAffected = affected.Except(currentlyAffected).ToArray();
                reverseStatusEffect(noLongerAffected);
            }
            elapsed += 1f;
        }

        // when effect has run its course, destroy the object 
        IsTriggered = false;
        Destroy(gameObject);
    }

    public void TriggerEffect()
    {
        // triggers to transition animations
        Animations.SetTrigger("Drop");
        Animations.SetTrigger("Effect");

        StartCoroutine(LoopEverySecond(duration: Duration));
    }
}

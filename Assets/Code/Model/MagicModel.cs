using UnityEngine;

public class MagicModel
{
    public float XLoc { get; set; }
    public float YLoc { get; set; }

    public enum MagicTypes
    {
        Damage,
        Status
    }

    public enum StatusEffects
    {
        Speed,
        Range,
        AttackSpeed,
        Damage
    }

    public Vector2 StartPosition { get; private set; }
    public MagicTypes MagicType { get; private set; }
    public StatusEffects StatusEffect { get; private set; }

    public MagicModel(Vector2 startPosition, MagicTypes magicType = MagicTypes.Damage, StatusEffects statusEffect = StatusEffects.Speed)
    {
        StartPosition = startPosition;
        SetPosition(startPosition);
        MagicType = magicType;
        StatusEffect = statusEffect;
    }
    public Vector2 Vector()
    {
        return new Vector2(XLoc, YLoc);
    }

    public Vector2 DirectionOfObject(Vector2 other)
    {
        return (other - Vector()).normalized;
    }

    public float DistanceToObject(Vector2 other)
    {
        return Vector2.Distance(Vector(), other);
    }

    public void SetPosition(Vector2 other)
    {
        XLoc = other.x;
        YLoc = other.y;
    }

}
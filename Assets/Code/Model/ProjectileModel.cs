using UnityEngine;

public class ProjectileModel
{
    public float XLoc { get; set; }

    public float YLoc { get; set; }

    public Vector2 StartPosition { get; private set; }

    public ProjectileModel(Vector2 startPosition)
    {
        StartPosition = startPosition;
        SetPosition(startPosition);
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

using System;
using UnityEngine;

public class EnemyPath : MonoBehaviour
{
    public GameObject[] waypoints;
    private int currentWaypoint = 0;

    private float lastWaypointSwitchTime;

    public Animator Animations;

    public float speed = 1.0f;

    private void Start()
    {
        lastWaypointSwitchTime = Time.time;
    }

    private void Update()
    {
        Vector2 startPosition = waypoints[currentWaypoint].transform.position;
        Vector2 endPosition = waypoints[currentWaypoint + 1].transform.position;

        float distance = Vector2.Distance(startPosition, endPosition);
        float totalTimeForPath = distance / speed;
        float currentTimeOnPath = Time.time - lastWaypointSwitchTime;
        gameObject.transform.position = Vector2.Lerp(
            startPosition,
            endPosition,
            currentTimeOnPath / totalTimeForPath
        );

        if (gameObject.transform.position.Equals(endPosition))
        {
            if (currentWaypoint < waypoints.Length - 2)
            {
                currentWaypoint++;
                lastWaypointSwitchTime = Time.time;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}

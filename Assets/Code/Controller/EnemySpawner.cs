using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;

    [SerializeField] private float spawnInterval = 10f;

    [SerializeField] private Vector2 spawnPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnEnemies(spawnInterval, enemyPrefab));
    }

    // Update is called once per frame
    private IEnumerator SpawnEnemies(float interval, GameObject enemyPrefab)
    {
        yield return new WaitForSeconds(interval);
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        StartCoroutine(SpawnEnemies(interval, newEnemy));
    }
}

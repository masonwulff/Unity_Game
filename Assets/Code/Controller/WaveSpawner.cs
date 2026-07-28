using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public TestSystem drawHand;

    public bool Victory = true;

    public WaveModel waveModel;
    public int waveMoney = 5;

    [System.Serializable]
    public class WaveEnemy
    {
        public GameObject prefab;
        public int count = 1;
    }

    [System.Serializable]
    public class Wave
    {
        public WaveEnemy[] enemies;
        public float timeBetweenEnemies = 1f;
        public float timeBeforeNextWave = 5f;
    }

    [SerializeField]
    private Wave[] waves;

    [SerializeField]
    private Vector3 spawnPosition;

    [SerializeField]
    private string enemyTag = "Enemy";

    private int currentWave = 0;

    void Start()
    {
        StartCoroutine(SpawnWaves());
        waveModel = BoardManager.Manager.waveModel;
    }

    private IEnumerator SpawnWaves()
    {
        while (currentWave < waves.Length)
        {
            Wave wave = waves[currentWave];

            List<GameObject> spawnPool = new List<GameObject>();

            foreach (WaveEnemy waveEn in wave.enemies)
            {
                for (int i = 0; i < waveEn.count; i++)
                {
                    spawnPool.Add(waveEn.prefab);
                }
            }

            while (spawnPool.Count > 0)
            {
                int randomIndex = Random.Range(0, spawnPool.Count);
                GameObject prefabToSpawn = spawnPool[randomIndex];

                spawnPool.RemoveAt(randomIndex);

                GameObject enemy = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
                enemy.tag = enemyTag;

                yield return new WaitForSeconds(wave.timeBetweenEnemies);
            }

            while (GameObject.FindGameObjectsWithTag(enemyTag).Length > 0)
            {
                yield return null;
            }

            BoardManager.Manager.playerModel.GainMoney(waveMoney);
            drawHand.DrawNewHand();
            yield return new WaitForSeconds(wave.timeBeforeNextWave);
            currentWave++;
        }
        waveModel.SweetVictory();
    }
}

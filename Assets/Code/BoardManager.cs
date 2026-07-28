using System;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Manager { get; private set; }

    public AudioSource MoneyAudio;

    public AudioSource SoundTrack;

    public AudioSource ClickSound;

    public PlayerModel playerModel { get; private set; }
    public List<TowerController> Towers { get; set; }
    public List<EnemyWaypointController> Enemies { get; set; }

    public WaveModel waveModel;

    private System.Random generator;

    // to initialize the BoardMananger and make it a singleton
    void Awake()
    {
        if (Manager == null)
        {
            Manager = this;
            generator = new System.Random();
            playerModel = new PlayerModel
            {
                MoneyAudio = MoneyAudio
            };
            waveModel = new WaveModel();
            Towers = new List<TowerController>();
            Enemies = new List<EnemyWaypointController>();
            SoundTrack.Play();
        }
        // if something create another board
        else
        {
            Debug.LogWarning("Duplicate BoardManager detected! Destroying the new one.");
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ClickSound.Play();
        }
    }

    public void EnemyEnterTower(int amount)
    {
        playerModel.TakeDamage(amount);
    }

    // if the player looses some money
    public void EnemyStealMoney(int amount)
    {
        playerModel.LoseMoney(amount);
    }

    // to get a random number between zero and one
    public bool RandomFlip(float probability)
    {
        var randValue = (float)generator.NextDouble();

        return randValue < probability;
    }

    // to a get a random number that is a integer between low and high
    public int RandomInt(int low, int high)
    {
        return generator.Next(low, high);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1.0f;
    }

    public void PauseGame()
    {
        Time.timeScale = 0.0f;
    }
}

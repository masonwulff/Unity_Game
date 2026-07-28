using System;
using UnityEngine;

//this is manage the player's health and money
public class WaveModel : IObservable<WaveModel>
{
    public bool Victory = false;

    public void SweetVictory()
    {
        Victory = true;
        NotifyAll();
    }

    public override WaveModel GetObserved()
    {
        return this;
    }
}

using System.Collections;
// using System.Diagnostics;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public float Duration { get; set; }
    public bool Ready { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Ready = true;
    }

    public void StartTimer()
    {
        Ready = false;

        //this will call a function in a new "thread" of execution
        StartCoroutine(Cooldown());
    }

    private IEnumerator Cooldown()
    {
        // this tells unity to wait for "Duration" amount of seconds
        //i.e. it returns thsi time object to specify how long to wait
        yield return new WaitForSeconds(Duration);

        Ready = true;
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryController : MonoBehaviour, IObserver<WaveModel>
{
    public Canvas VictoryCanvas;

    public AudioSource VictoryMusic;


    [SerializeField]
    private float time;

    [SerializeField]
    private string mainMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ToggleUI(false);
        BoardManager.Manager.waveModel.Register(this);
    }

    public void Notify(WaveModel model)
    {
        if (model.Victory)
        {
            //BoardManager.Manager.PauseGame();
            ToggleUI(true);
            StartCoroutine(WaitAndLoad());
        }
    }

    private IEnumerator WaitAndLoad()
    {
        BoardManager.Manager.SoundTrack.Stop();
        yield return new WaitForSeconds(2);
        VictoryMusic.Play();
        yield return new WaitForSeconds(time);

        SceneManager.LoadScene(mainMenu);
    }

    private void ToggleUI(bool enable)
    {
        VictoryCanvas.enabled = enable;
    }
}

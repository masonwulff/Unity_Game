using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour, IObserver<PlayerModel>
{
    public Canvas GameOverCanvas;

    public AudioSource GameOverMusic;
    public AudioSource soundTrack;

    [SerializeField]
    private float time;

    [SerializeField]
    private string mainMenu;

    void Start()
    {
        ToggleUI(false);
        BoardManager.Manager.playerModel.Register(this);
    }

    public void Notify(PlayerModel model)
    {
        if (model.Health == 0)
        {
            ToggleUI(true);
            StartCoroutine(WaitAndLoad());
        }
    }

    private IEnumerator WaitAndLoad()
    {
        // pause current music, play game over sound, then go back to menu
        BoardManager.Manager.SoundTrack.Stop();
        yield return new WaitForSeconds(2);
        GameOverMusic.Play();
        yield return new WaitForSeconds(time);

        SceneManager.LoadScene(mainMenu);
    }

    private void ToggleUI(bool enable)
    {
        GameOverCanvas.enabled = enable;
    }
}

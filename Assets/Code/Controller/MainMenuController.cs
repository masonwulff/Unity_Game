using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField]
    private string gameSceneName;

    public void PlayLevel1()
    {
        SceneManager.LoadScene("scene1");
    }

    public void PlayLevel2()
    {
        SceneManager.LoadScene("scene2");
    }

    public void PlayLevel3()
    {
        SceneManager.LoadScene("scene3");
    }

    public void Quit()
    {
        Debug.Log("please quit");
        UnityEditor.EditorApplication.isPlaying = false;
    }
}

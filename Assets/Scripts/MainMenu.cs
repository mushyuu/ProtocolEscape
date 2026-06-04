using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioSource menuMusic;
    public AudioSource flickeringLightSound;

    public void OnStartClick()
    {
        menuMusic.Stop();
        flickeringLightSound.Stop();

        SceneManager.LoadScene("GameAspect");
    }

    public void OnExitClick()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
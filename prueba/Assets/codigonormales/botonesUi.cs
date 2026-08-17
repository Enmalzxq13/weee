using UnityEngine;
using UnityEngine.SceneManagement;

public class botonesUI : MonoBehaviour
{

    public string mainMenuScene = "MainMenu";

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
        Time.timeScale = 1f;
    }
}
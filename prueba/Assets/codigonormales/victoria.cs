using UnityEngine;
using UnityEngine.SceneManagement;

public class victoria : MonoBehaviour
{

    public GameObject victoryPanel;

    void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void ShowVictory()
    {
        Time.timeScale = 0f;
        if (victoryPanel != null)
            victoryPanel.SetActive(true);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void GoToCredits()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Creditos");
    }

    public void GoToGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Juego");
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}

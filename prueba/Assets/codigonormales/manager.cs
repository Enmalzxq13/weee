using UnityEngine;

public class manager : MonoBehaviour
{
 
    public static manager instance;

    [Header("UI Panels")]
    public GameObject victoryPanel;
    public GameObject gameOverPanel;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void Victory()
    {
        Time.timeScale = 0f;
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
        Debug.Log("¡Victoria!");
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        Debug.Log("Game Over");
    }
}

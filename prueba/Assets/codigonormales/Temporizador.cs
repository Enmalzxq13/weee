using UnityEngine;
using UnityEngine.UI;


public class Temporizador : MonoBehaviour
{

    [Header("Configuración del temporizador")]
    public Text timerText;        // referencia al texto UI
    public float startTime = 120f; // tiempo inicial en segundos

    private float remainingTime;
    private bool isRunning = true;

    void Start()
    {
        remainingTime = startTime;
    }

    void Update()
    {
        if (isRunning && remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            if (remainingTime < 0) remainingTime = 0;

            int minutes = Mathf.FloorToInt(remainingTime / 60f);
            int seconds = Mathf.FloorToInt(remainingTime % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            if (remainingTime <= 0)
            {
                EndTimer();
            }
        }
    }

    void EndTimer()
    {
        isRunning = false;
        Debug.Log("¡Tiempo terminado, ganaste!");

        // Llamar al VictoryManager para mostrar la pantalla de victoria
        victoria victory = FindObjectOfType<victoria>();
        if (victory != null)
        {
            victory.ShowVictory();
        }
    }

    public bool IsRunning()
    {
        return isRunning;
    }
}

using UnityEngine;
using UnityEngine.UI;


public class Temporizador : MonoBehaviour
{
    public Text timerText;
    public float startTime = 120f;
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
                isRunning = false;
            }
        }
    }

    public bool IsRunning()
    {
        return isRunning;
    }   
}

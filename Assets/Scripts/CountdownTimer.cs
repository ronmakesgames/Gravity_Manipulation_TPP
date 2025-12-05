using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float startTime = 120f;
    private float currentTime;
    private bool isRunning = false;

    [Header("HUD")]
    public TextMeshProUGUI timerText;

    private bool gameOverTriggered = false; 

    void Start()
    {
        currentTime = startTime;
        UpdateTimerDisplay();
        StartTimer();
    }

    void Update()
    {
        if (!isRunning) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0 && !gameOverTriggered)
        {
            currentTime = 0;
            isRunning = false;
            gameOverTriggered = true;

            // Only GameOver if NOT all cubes collected
            if (GameManager.Instance.collectedCubes < GameManager.Instance.totalCubes)
            {
                GameManager.Instance.TriggerGameOver();
            }
            // If all cubes are collected, GameFinishedPanel is already shown
        }

        UpdateTimerDisplay();
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        currentTime = startTime;
        gameOverTriggered = false; 
        UpdateTimerDisplay();
    }
}

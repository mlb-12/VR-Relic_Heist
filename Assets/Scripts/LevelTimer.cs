
using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float timeRemaining = 180f;

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public GameObject timeOutPanel;

    private bool timerRunning = true;

    void Start()
    {
        // Start the timer at 180 seconds
        timeRemaining = 180f;
        timerRunning = true;

        if (timeOutPanel != null)
            timeOutPanel.SetActive(false);

        UpdateTimerDisplay();
    }

    void Update()
    {
        if (!timerRunning)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerRunning = false;

            UpdateTimerDisplay();
            TimerFinished();
            return;
        }

        UpdateTimerDisplay();
    }

    void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = "TIME: " + seconds + "s";
    }

    void TimerFinished()
    {
        Debug.Log("TIME OUT!");

        if (timeOutPanel != null)
            timeOutPanel.SetActive(true);
    }

    public void ReduceTime(float amount)
    {
        if (!timerRunning)
            return;

        timeRemaining -= amount;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerRunning = false;

            UpdateTimerDisplay();
            TimerFinished();
            return;
        }

        UpdateTimerDisplay();
    }

    public void StopTimer()
    {
        timerRunning = false;
        UpdateTimerDisplay();
    }
}
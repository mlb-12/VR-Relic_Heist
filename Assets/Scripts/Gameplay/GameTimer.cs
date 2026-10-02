using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float startingTime = 60f;

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public GameObject failedPanel;

    private float currentTime;
    private bool timerRunning = false;

    void Start()
    {
        currentTime = startingTime;
        timerRunning = true;

        UpdateTimerUI();
    }

    void Update()
    {
        // IMPORTANT:
        // If timer is stopped, do absolutely nothing.
        if (!timerRunning)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            timerRunning = false;

            UpdateTimerUI();

            TimerFinished();
            return;
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(currentTime);

        if (timerText != null)
            timerText.text = "TIME: " + seconds;

        if (scoreText != null)
            scoreText.text = "SCORE: " + seconds;
    }

    void TimerFinished()
    {
        Debug.Log("MISSION FAILED - TIME RAN OUT!");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (failedPanel != null)
            failedPanel.SetActive(true);
    }

    public void ReduceTime(float amount)
    {
        // Don't allow penalties after the level has ended
        if (!timerRunning)
            return;

        currentTime -= amount;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            timerRunning = false;

            UpdateTimerUI();

            TimerFinished();
            return;
        }

        UpdateTimerUI();
    }

    public float GetRemainingTime()
    {
        return currentTime;
    }

    public void StopTimer()
    {
        Debug.Log("TIMER STOPPED");

        timerRunning = false;

        // Update one final time so the final score stays visible
        UpdateTimerUI();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
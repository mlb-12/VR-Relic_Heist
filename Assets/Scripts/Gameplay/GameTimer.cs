using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float startingTime = 60f;

    [Header("UI")]
    public TextMeshProUGUI timerText;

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

        timerText.text = "TIME: " + seconds;
    }

    void TimerFinished()
    {
        Debug.Log("MISSION FAILED - TIME RAN OUT!");
    }

    public void ReduceTime(float amount)
    {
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
}
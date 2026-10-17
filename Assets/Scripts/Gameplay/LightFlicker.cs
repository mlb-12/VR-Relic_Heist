
using UnityEngine;

public class LightFlickers : MonoBehaviour
{
    [Header("Light Settings")]
    public Light[] lightsToFlicker;

    [Header("Flicker Settings")]
    public float flickerInterval = 0.15f;
    public float minimumIntensity = 0.1f;
    public float maximumIntensity = 1f;

    [Header("Timer Settings")]
    public float flickerStartTime = 15f;

    private float flickerTimer;
    private bool isFlickering = false;

    private float[] originalIntensities;

    void Start()
    {
        if (lightsToFlicker == null ||
            lightsToFlicker.Length == 0)
        {
            Debug.LogWarning(
                "No lights assigned to LightFlicker!"
            );
            return;
        }

        originalIntensities = new float[lightsToFlicker.Length];

        for (int i = 0; i < lightsToFlicker.Length; i++)
        {
            if (lightsToFlicker[i] != null)
            {
                originalIntensities[i] =
                    lightsToFlicker[i].intensity;
            }
        }
    }

    void Update()
    {
        GameTimer gameTimer =
            FindFirstObjectByType<GameTimer>();

        if (gameTimer == null)
            return;

        float remainingTime =
            gameTimer.GetRemainingTime();

        // Start flickering during the last 15 seconds
        if (remainingTime <= flickerStartTime &&
            remainingTime > 0f)
        {
            isFlickering = true;
        }
        else
        {
            isFlickering = false;
        }

        if (isFlickering)
        {
            flickerTimer += Time.deltaTime;

            if (flickerTimer >= flickerInterval)
            {
                flickerTimer = 0f;
                FlickerLights();
            }
        }
        else
        {
            RestoreLights();
        }
    }

    void FlickerLights()
    {
        foreach (Light lightSource in lightsToFlicker)
        {
            if (lightSource == null)
                continue;

            // Randomly change the light intensity
            lightSource.intensity = Random.Range(
                minimumIntensity,
                maximumIntensity
            );
        }
    }

    void RestoreLights()
    {
        if (lightsToFlicker == null ||
            originalIntensities == null)
            return;

        for (int i = 0; i < lightsToFlicker.Length; i++)
        {
            if (lightsToFlicker[i] != null)
            {
                lightsToFlicker[i].intensity =
                    originalIntensities[i];
            }
        }

        flickerTimer = 0f;
    }
}


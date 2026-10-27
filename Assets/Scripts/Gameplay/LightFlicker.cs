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

    [Header("Security Alarm")]
    public AudioSource securityAlarmSource;

    [Header("Emergency Lighting")]
    public Light[] emergencyRedLights;

    public float emergencyLightIntensity = 3f;
    public bool flashEmergencyLights = true;

    private float flickerTimer;
    private bool isFlickering = false;
    private bool lockdownTriggered = false;

    private float[] originalIntensities;
    private GameTimer gameTimer;

    void Start()
    {
        gameTimer = FindFirstObjectByType<GameTimer>();

        if (lightsToFlicker == null ||
            lightsToFlicker.Length == 0)
        {
            Debug.LogWarning(
                "No lights assigned to LightFlickers!"
            );
            return;
        }

        originalIntensities =
            new float[lightsToFlicker.Length];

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
        if (gameTimer == null)
            return;

        float remainingTime =
            gameTimer.GetRemainingTime();

        // Flicker during the last 15 seconds
        // OR immediately after relic collection.
        bool timerWarning =
            remainingTime <= flickerStartTime &&
            remainingTime > 0f;

        isFlickering =
            timerWarning || lockdownTriggered;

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

    void ActivateEmergencyLights()
    {
        if (emergencyRedLights == null)
            return;

        foreach (Light emergencyLight in emergencyRedLights)
        {
            if (emergencyLight == null)
                continue;

            emergencyLight.intensity = emergencyLightIntensity;
        }
    }
    public void TriggerLockdown()
    {
        if (lockdownTriggered)
            return;

        lockdownTriggered = true;

        ActivateEmergencyLights();

        Debug.Log("SECURITY LOCKDOWN: LIGHTS FLICKERING!");

        // Start the security alarm
        if (securityAlarmSource != null)
        {
            if (!securityAlarmSource.isPlaying)
            {
                securityAlarmSource.Play();
            }
        }
        else
        {
            Debug.LogWarning(
                "Security alarm AudioSource is not assigned!"
            );
        }
    }

    void FlickerLights()
    {
        // Flicker the normal room lights
        if (lightsToFlicker != null)
        {
            foreach (Light lightSource in lightsToFlicker)
            {
                if (lightSource == null)
                    continue;

                lightSource.intensity = Random.Range(
                    minimumIntensity,
                    maximumIntensity
                );
            }
        }

        // Flash the red emergency lights during lockdown
        if (lockdownTriggered && flashEmergencyLights &&
            emergencyRedLights != null)
        {
            foreach (Light emergencyLight in emergencyRedLights)
            {
                if (emergencyLight == null)
                    continue;

                emergencyLight.intensity = Random.Range(
                    0f,
                    emergencyLightIntensity
                );
            }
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
    public void StopSecurityAlarm()
    {
        // Stop the alarm
        if (securityAlarmSource != null &&
            securityAlarmSource.isPlaying)
        {
            securityAlarmSource.Stop();
        }

        // End the lockdown
        lockdownTriggered = false;

        // Turn off emergency lights
        if (emergencyRedLights != null)
        {
            foreach (Light emergencyLight in emergencyRedLights)
            {
                if (emergencyLight == null)
                    continue;

                emergencyLight.intensity = 0f;
            }
        }

        // Restore normal room lighting
        RestoreLights();

        Debug.Log("SECURITY LOCKDOWN ENDED.");
    }
}

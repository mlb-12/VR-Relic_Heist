using UnityEngine;

public class LaserTrapPressurePlate : MonoBehaviour
{
    [Header("Plate Movement")]
    public Transform plateVisual;
    public float pressDepth = 0.04f;
    public float pressSpeed = 3f;

    [Header("Player Detection")]
    public string playerTag = "Player";

    [Header("Audio")]
    public AudioSource plateAudio;

    [Header("Particle Effect")]
    public ParticleSystem activationEffect;

    [Header("Laser Roots")]
    public GameObject[] laserRoots;

    private Vector3 originalPosition;
    private Vector3 pressedPosition;
    private bool activated = false;

    private void Start()
    {
        if (plateVisual != null)
        {
            originalPosition = plateVisual.localPosition;

            pressedPosition =
                originalPosition - Vector3.up * pressDepth;
        }

        SetLasers(false);

        // Ensure particles don't play automatically.
        if (activationEffect != null)
        {
            activationEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }

    private void Update()
    {
        if (plateVisual == null)
            return;

        Vector3 targetPosition = activated
            ? pressedPosition
            : originalPosition;

        plateVisual.localPosition = Vector3.MoveTowards(
            plateVisual.localPosition,
            targetPosition,
            pressSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activated)
            return;

        if (!other.CompareTag(playerTag))
            return;

        activated = true;

        // Play the pressure plate sound.
        if (plateAudio != null)
            plateAudio.Play();

        // Play the particle burst.
        if (activationEffect != null)
            activationEffect.Play();

        // Activate the lasers permanently.
        SetLasers(true);

        Debug.Log("Pressure plate activated!");
    }

    private void SetLasers(bool state)
    {
        if (laserRoots == null)
            return;

        foreach (GameObject laserRoot in laserRoots)
        {
            if (laserRoot == null)
                continue;

            // Main laser beam.
            LineRenderer rootLine =
                laserRoot.GetComponent<LineRenderer>();

            if (rootLine != null)
                rootLine.enabled = state;

            // Laser glow.
            Transform glow =
                laserRoot.transform.Find("LaserGlow");

            if (glow != null)
            {
                LineRenderer glowLine =
                    glow.GetComponent<LineRenderer>();

                if (glowLine != null)
                    glowLine.enabled = state;
            }

            // Laser damage trigger.
            Transform trigger =
                laserRoot.transform.Find("LaserTrigger");

            if (trigger != null)
            {
                Collider triggerCollider =
                    trigger.GetComponent<Collider>();

                if (triggerCollider != null)
                    triggerCollider.enabled = state;
            }
        }
    }
}

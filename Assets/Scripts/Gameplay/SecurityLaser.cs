using UnityEngine;
[ExecuteAlways]
public class SecurityLaser : MonoBehaviour
{
    [Header("Laser Points")]
    public Transform startPoint;
    public Transform endPoint;

    [Header("Laser Visual")]
    public LineRenderer lineRenderer;
    public float beamWidth = 0.025f;

    [Header("Laser Trigger")]
    public BoxCollider laserTrigger;
    public float triggerThickness = 0.15f;

    [Header("Timer Penalty")]
    public float timePenalty = 5f;

    [Header("Audio")]
    public AudioClip hitSound;
    public float hitVolume = 0.7f;

    private GameTimer gameTimer;
    private bool playerInside = false;

    private void Start()
    {
        gameTimer = FindFirstObjectByType<GameTimer>();

        if (gameTimer == null)
        {
            Debug.LogError("GameTimer was not found in the scene.");
        }

        UpdateLaser();
    }

    private void Update()
    {
        UpdateLaser();
    }

    private void UpdateLaser()
    {
        if (startPoint == null || endPoint == null)
            return;

        Vector3 start = startPoint.position;
        Vector3 end = endPoint.position;

        // Update visible laser
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;

            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, end);

            lineRenderer.startWidth = beamWidth;
            lineRenderer.endWidth = beamWidth;
        }

        // Update invisible trigger
        if (laserTrigger != null)
        {
            Vector3 direction = end - start;
            float length = direction.magnitude;

            laserTrigger.transform.position =
                (start + end) / 2f;

            if (length > 0.001f)
            {
                laserTrigger.transform.rotation =
                    Quaternion.LookRotation(direction);
            }

            laserTrigger.size = new Vector3(
                triggerThickness,
                triggerThickness,
                length
            );
        }
    }

    private void OnTriggerEnter(Collider other)
{
    if (!other.CompareTag("Player"))
        return;

    if (playerInside)
        return;

    playerInside = true;

        if (gameTimer != null)
        {
            gameTimer.ReduceTime(timePenalty);
            gameTimer.RegisterLaserHit();
        }

        if (hitSound != null)
    {
        Debug.Log("LASER HIT AUDIO PLAYING");

        AudioSource.PlayClipAtPoint(
            hitSound,
            transform.position,
            hitVolume
        );
    }
    else
    {
        Debug.LogWarning("HIT SOUND IS NOT ASSIGNED!");
    }

    Debug.Log("LASER HIT! -" + timePenalty + " seconds");
}

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;
    }
}
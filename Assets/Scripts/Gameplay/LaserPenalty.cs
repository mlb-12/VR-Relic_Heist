using UnityEngine;

public class LaserPenalty : MonoBehaviour
{
    public float timePenalty = 5f;

    private LevelTimer timer;

    void Start()
    {
        timer = FindFirstObjectByType<LevelTimer>();

        if (timer == null)
            Debug.LogError("LaserPenalty: LevelTimer not found!");
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Laser touched: " + other.name);

        if (!other.CompareTag("Player") &&
            !other.transform.root.CompareTag("Player"))
        {
            Debug.Log("The touching object is not tagged Player.");
            return;
        }

        if (timer == null)
            timer = FindFirstObjectByType<LevelTimer>();

        if (timer == null)
        {
            Debug.LogError("No LevelTimer found!");
            return;
        }

        timer.ReduceTime(timePenalty);
        Debug.Log("PENALTY APPLIED: 5 seconds!");
    }
}
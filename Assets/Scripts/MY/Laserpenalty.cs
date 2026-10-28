
using UnityEngine;

public class Laserpenalty : MonoBehaviour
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
        if (!other.CompareTag("Player") &&
            !other.transform.root.CompareTag("Player"))
            return;

        if (timer == null)
            timer = FindFirstObjectByType<LevelTimer>();

        if (timer == null)
        {
            Debug.LogError("LevelTimer not found!");
            return;
        }

        timer.RegisterLaserHit();
        timer.ReduceTime(timePenalty);

        Debug.Log("LASER HIT: -5 seconds and -100 points");
    }
}

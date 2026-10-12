
using UnityEngine;

public class MovingLaserReverse : MonoBehaviour
{
    [Header("Laser Movement")]
    public Vector3 movementDirection = Vector3.left;
    public float movementDistance = 3f;
    public float movementSpeed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement =
            Mathf.Sin(Time.time * movementSpeed) * movementDistance;

        transform.position =
            startPosition +
            movementDirection.normalized * movement;
    }
}

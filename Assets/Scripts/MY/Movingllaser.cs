using UnityEngine;

public class Movingllaser : MonoBehaviour
{
    [Header("Laser Movement")]
    public Vector3 movementDirection = Vector3.right;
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

using UnityEngine;

public class LaserForwardBack : MonoBehaviour
{
    public Vector3 direction = Vector3.forward;
    public float distance = 3f;
    public float speed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float movement = Mathf.PingPong(Time.time * speed, distance);
        transform.localPosition = startPos + direction.normalized * movement;
    }
}

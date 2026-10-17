using UnityEngine;

public class MovingSecurityLaser : MonoBehaviour
{
    [Header("Target")]
    public Transform endPoint;          // the laser's end point object

    [Header("Movement")]
    public float moveSpeed = 1.5f;      // how fast it goes up and down
    public float moveDistance = 1f;     // how far it moves up and down from the start position

    [Header("Movement Axis")]
    public Vector3 moveAxis = Vector3.up;

    private Vector3 startLocalPosition;

    private void Start()
    {
        if (endPoint == null)
        {
            Debug.LogError("End Point is not assigned on MovingSecurityLaser.");
            enabled = false;
            return;
        }

        startLocalPosition = endPoint.localPosition;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * moveSpeed) * moveDistance;

        endPoint.localPosition =
            startLocalPosition + moveAxis.normalized * offset;
    }
}

using UnityEngine;

public class LaserRotator : MonoBehaviour
{
    [Header("Laser Rotation Settings")]
    public float rotationSpeed = 30f;

    [Header("Rotation Axis")]
    public Vector3 rotationAxis = Vector3.forward;

    private void Update()
    {
        transform.Rotate(
            rotationAxis.normalized,
            rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }
}

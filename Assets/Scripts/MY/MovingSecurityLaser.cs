using UnityEngine;

public class MovingSecurityLaser : MonoBehaviour
{
    [Header("Movement")]
    public float rotationSpeed = 50f;

    [Header("Movement Axis")]
    public Vector3 rotationAxis = Vector3.up;

    private void Update()
    {
        transform.Rotate(
            rotationAxis,
            rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }
}
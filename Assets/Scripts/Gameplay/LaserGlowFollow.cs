using UnityEngine;
[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class LaserGlowFollow : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;

    private LineRenderer line;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
    }

    private void Update()
    {
        if (startPoint == null || endPoint == null)
            return;

        line.SetPosition(0, startPoint.position);
        line.SetPosition(1, endPoint.position);
    }
}
using UnityEngine;

public class LaserMotion : MonoBehaviour
{
    public enum LaserType { Rotate, Sweep, Slide, Blink }
    public LaserType type;
    public float speed = 30f;
    public float amount = 45f;
    public Vector3 axis = Vector3.up;
    public float onTime = 1.5f, offTime = 1f;

    Vector3 startPos; Quaternion startRot;
    float timer; bool on = true;
    Renderer[] rends; Collider[] cols;

    void Awake()
    {
        startPos = transform.localPosition;
        startRot = transform.localRotation;
        rends = GetComponentsInChildren<Renderer>(true);
        cols = GetComponentsInChildren<Collider>(true);
    }

    void Update()
    {
        float wave = Mathf.Sin(Time.time * speed * 0.05f);
        switch (type)
        {
            case LaserType.Rotate:
                transform.Rotate(axis, speed * Time.deltaTime); break;
            case LaserType.Sweep:
                transform.localRotation = startRot * Quaternion.AngleAxis(wave * amount, axis); break;
            case LaserType.Slide:
                transform.localPosition = startPos + axis * wave * amount; break;
            case LaserType.Blink:
                timer += Time.deltaTime;
                if (timer > (on ? onTime : offTime))
                {
                    timer = 0; on = !on;
                    foreach (var r in rends) r.enabled = on;
                    foreach (var c in cols) c.enabled = on;
                }
                break;
        }
    }
}
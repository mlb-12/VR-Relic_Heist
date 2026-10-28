using UnityEngine;

public class SpawnRingPulse : MonoBehaviour
{
    [Header("Glow Settings")]
    public Renderer ringRenderer;
    public Color glowColor = new Color(0f, 0.8f, 1f);
    public float minIntensity = 1f;
    public float maxIntensity = 3f;
    public float pulseSpeed = 1.5f;

private Material ringMaterial;

    void Start()
    {
        if (ringRenderer == null)
            ringRenderer = GetComponent<Renderer>();

        if (ringRenderer == null)
        {
            Debug.LogError("SpawnRingPulse: No Renderer found!");
            enabled = false;
            return;
        }

        ringMaterial = ringRenderer.material;
    }

    void Update()
    {
        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, pulse);

        ringMaterial.EnableKeyword("_EMISSION");
        ringMaterial.SetColor("_EmissionColor", glowColor * intensity);
    }

    private void OnDestroy()
    {
        if (ringMaterial != null)
            Destroy(ringMaterial);
    }


}

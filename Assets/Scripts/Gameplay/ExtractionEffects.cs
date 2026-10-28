using UnityEngine;

public class ExtractionEffects : MonoBehaviour
{
    [Header("Extraction Ring")]
    public Renderer glowRing;
    public Color glowColor = new Color(0f, 0.8f, 1f);
    public float minIntensity = 1f;
    public float maxIntensity = 4f;
    public float pulseSpeed = 2f;

    [Header("Extraction Particles")]
    public ParticleSystem extractionParticles;

    [Tooltip("Radius around the extraction platform.")]
    public float particleRadius = 1.3f;

    [Tooltip("Height at which particles rise.")]
    public float particleHeight = 1.2f;

    [Tooltip("Particles emitted per second.")]
    public float emissionRate = 35f;

    [Tooltip("How quickly particles rise.")]
    public float upwardSpeed = 0.5f;

    private MaterialPropertyBlock propertyBlock;
    private float currentIntensity;
    private bool activated;

    private static readonly int EmissionColor =
        Shader.PropertyToID("_EmissionColor");

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();

        // Keep the extraction particles disabled at startup.
        if (extractionParticles != null)
        {
            extractionParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            ConfigureParticles();
        }
        else
        {
            Debug.LogWarning(
                "ExtractionEffects: Extraction Particles not assigned."
            );
        }
    }

    private void Update()
    {
        // Preserve the existing ring glow behaviour.
        if (glowRing == null)
            return;

        float intensity = activated
            ? maxIntensity
            : Mathf.Lerp(
                minIntensity,
                maxIntensity,
                (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f
            );

        currentIntensity = Mathf.Lerp(
            currentIntensity,
            intensity,
            Time.deltaTime * 3f
        );

        glowRing.GetPropertyBlock(propertyBlock);

        propertyBlock.SetColor(
            EmissionColor,
            glowColor * currentIntensity
        );

        glowRing.SetPropertyBlock(propertyBlock);
    }

    private void ConfigureParticles()
    {
        var main = extractionParticles.main;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startLifetime = 1.5f;
        main.startSpeed = upwardSpeed;
        main.startSize = 0.08f;
        main.startColor = new Color(0.1f, 0.85f, 1f, 0.9f);
        main.gravityModifier = 0f;
        main.maxParticles = 1000;

        var emission = extractionParticles.emission;
        emission.enabled = true;
        emission.rateOverTime = emissionRate;

        var shape = extractionParticles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = particleRadius;
        shape.radiusThickness = 0.15f;
        shape.arc = 360f;

        var velocity = extractionParticles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = 0f;
        velocity.y = upwardSpeed;
        velocity.z = 0f;

        var size = extractionParticles.sizeOverLifetime;
        size.enabled = true;

        AnimationCurve sizeCurve = new AnimationCurve(
            new Keyframe(0f, 0.2f),
            new Keyframe(0.25f, 1f),
            new Keyframe(1f, 0f)
        );

        size.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        // Prevent particles from being emitted before extraction.
        extractionParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
    }

    public void ActivateExtraction()
    {
        activated = true;

        if (extractionParticles != null &&
            !extractionParticles.isPlaying)
        {
            extractionParticles.Play(true);
        }

        Debug.Log("EXTRACTION ENERGY ACTIVATED!");
    }

    public void DeactivateExtraction()
    {
        activated = false;

        if (extractionParticles != null)
        {
            extractionParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }
}


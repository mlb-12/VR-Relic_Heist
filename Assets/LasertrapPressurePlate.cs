using UnityEngine;

using UnityEngine;

public class LasertrapPressurePlate : MonoBehaviour
{
    [Header("Plate Movement")]
    public Transform plateVisual;
    public float pressDepth = 0.04f;
    public float pressSpeed = 3f;

    [Header("Player Detection")]
    public string playerTag = "Player";

    [Header("Audio")]
    public AudioSource plateAudio;

    [Header("Particle Effect")]
    public ParticleSystem activationEffect;

    [Header("Laser Roots")]
    public GameObject[] laserRoots;

    private Vector3 originalPosition;
    private Vector3 pressedPosition;
    private bool activated = false;

    private void Start()
    {
        if (plateAudio == null)
            plateAudio = GetComponent<AudioSource>();

        if (plateVisual != null)
        {
            originalPosition = plateVisual.localPosition;
            pressedPosition = originalPosition - Vector3.up * pressDepth;
        }

        SetLasers(false);

        if (activationEffect != null)
            activationEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void Update()
    {
        if (plateVisual == null)
            return;

        Vector3 target = activated ? pressedPosition : originalPosition;
        plateVisual.localPosition = Vector3.MoveTowards(
            plateVisual.localPosition, target, pressSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Plate touched by: " + other.name);

        if (activated)
            return;

        if (!other.CompareTag(playerTag) && !other.transform.root.CompareTag(playerTag))
            return;

        activated = true;

        if (plateAudio != null)
            plateAudio.Play();

        if (activationEffect != null)
            activationEffect.Play();

        SetLasers(true);
        Debug.Log("Pressure plate activated!");
    }

    private void SetLasers(bool state)
    {
        if (laserRoots == null)
            return;

        foreach (GameObject laserRoot in laserRoots)
        {
            if (laserRoot != null)
                laserRoot.SetActive(state);
        }
    }
}
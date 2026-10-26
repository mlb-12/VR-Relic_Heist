using UnityEngine;

public class PlayerHitSound : MonoBehaviour
{
    public AudioClip hitSound;
    [Range(0f, 1f)] public float volume = 0.5f;
    public float cooldown = 1.5f;
    public float ignoreFeetHeight = 0.5f;

    private AudioSource source;
    private CharacterController cc;
    private float nextTime;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ignore floor and ceiling
        if (Mathf.Abs(hit.normal.y) > 0.5f) return;

        // Ignore stairs and low steps (hits near the feet)
        float feetY = transform.position.y + cc.center.y - cc.height / 2f;
        if (hit.point.y < feetY + ignoreFeetHeight) return;

        // Wait between sounds
        if (Time.time < nextTime) return;
        nextTime = Time.time + cooldown;

        if (hitSound != null)
            source.PlayOneShot(hitSound, volume);
    }
}
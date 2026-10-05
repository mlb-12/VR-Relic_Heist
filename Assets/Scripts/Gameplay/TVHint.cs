using UnityEngine;

public class TVHint : MonoBehaviour
{
    [Header("Hint")]
    [SerializeField] private GameObject hintText;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hintBeep;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hintText.SetActive(true);

            // Play beep once when hint appears
            if (audioSource != null && hintBeep != null)
            {
                audioSource.PlayOneShot(hintBeep);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hintText.SetActive(false);
        }
    }
}
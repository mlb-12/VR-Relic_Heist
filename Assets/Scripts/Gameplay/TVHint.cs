using UnityEngine;

public class TVHint : MonoBehaviour
{
    [SerializeField] private GameObject hintText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hintText.SetActive(true);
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
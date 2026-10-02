using UnityEngine;

public class DrawerInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Drawer Movement")]
    public Vector3 openOffset = new Vector3(0f, 0f, 0.5f);
    public float openSpeed = 2f;
    public float interactionDistance = 2f;

    [Header("Drawer Audio")]
    public AudioClip openSound;
    public AudioClip closeSound;
    public float soundVolume = 0.7f;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private bool isOpen = false;

    void Start()
    {
        closedPosition = transform.localPosition;
        openPosition = closedPosition + openOffset;
    }

    void Update()
    {
        Vector3 targetPosition = isOpen
            ? openPosition
            : closedPosition;

        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition,
            targetPosition,
            openSpeed * Time.deltaTime
        );
    }

    public void OpenDrawer()
    {
        // Prevent opening an already open drawer
        if (isOpen)
            return;

        isOpen = true;

        // Play open sound
        if (openSound != null)
        {
            AudioSource.PlayClipAtPoint(
                openSound,
                transform.position,
                soundVolume
            );
        }

        // Check if this drawer contains a relic
        RelicDrawer relicDrawer = GetComponent<RelicDrawer>();

        if (relicDrawer != null)
        {
            relicDrawer.RevealRelic();
        }

        Debug.Log("OPENED: " + gameObject.name);
    }

    public void CloseDrawer()
    {
        // Prevent closing an already closed drawer
        if (!isOpen)
            return;

        isOpen = false;

        // Play close sound
        if (closeSound != null)
        {
            AudioSource.PlayClipAtPoint(
                closeSound,
                transform.position,
                soundVolume
            );
        }

        Debug.Log("CLOSED: " + gameObject.name);
    }

    public bool IsOpen()
    {
        return isOpen;
    }
}
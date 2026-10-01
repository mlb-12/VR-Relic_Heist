using UnityEngine;

public class DrawerInteraction : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Drawer Movement")]
    public Vector3 openOffset = new Vector3(0f, 0f, 0.5f);
    public float openSpeed = 2f;
    public float interactionDistance = 2f;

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
        isOpen = true;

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
        isOpen = false;

        Debug.Log("CLOSED: " + gameObject.name);
    }

    public bool IsOpen()
    {
        return isOpen;
    }
}
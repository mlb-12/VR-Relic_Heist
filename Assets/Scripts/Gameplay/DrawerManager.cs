using UnityEngine;
using UnityEngine.InputSystem;

public class DrawerManager : MonoBehaviour
{
    public Transform player;
    public float interactionDistance = 2f;

    private DrawerInteraction currentOpenDrawer;

    void Update()
    {
        if (player == null)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            FindAndInteractWithClosestDrawer();
        }
    }

    void FindAndInteractWithClosestDrawer()
    {
        DrawerInteraction[] drawers =
            FindObjectsByType<DrawerInteraction>(
                FindObjectsSortMode.None
            );

        DrawerInteraction closestDrawer = null;
        float closestDistance = interactionDistance;

        foreach (DrawerInteraction drawer in drawers)
        {
            if (drawer == null)
                continue;

            Collider drawerCollider =
                drawer.GetComponent<Collider>();

            if (drawerCollider == null)
            {
                Debug.LogWarning(
                    "No Collider on drawer: " +
                    drawer.gameObject.name
                );

                continue;
            }

            // Find the closest actual point of the drawer collider
            Vector3 closestPoint =
                drawerCollider.ClosestPoint(player.position);

            float distance = Vector3.Distance(
                player.position,
                closestPoint
            );

            Debug.Log(
                drawer.gameObject.name +
                " distance = " +
                distance
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestDrawer = drawer;
            }
        }

        if (closestDrawer == null)
        {
            Debug.Log("NO DRAWER IN RANGE");
            return;
        }

        Debug.Log(
            "SELECTED DRAWER: " +
            closestDrawer.gameObject.name
        );

        // Close currently open drawer if it is different
        if (currentOpenDrawer != null &&
            currentOpenDrawer != closestDrawer)
        {
            currentOpenDrawer.CloseDrawer();
        }

        // Toggle selected drawer
        if (closestDrawer.IsOpen())
        {
            closestDrawer.CloseDrawer();
            currentOpenDrawer = null;
        }
        else
        {
            closestDrawer.OpenDrawer();
            currentOpenDrawer = closestDrawer;
        }
    }
}
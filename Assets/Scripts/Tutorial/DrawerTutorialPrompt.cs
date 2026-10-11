using UnityEngine;

public class DrawerTutorialPrompt : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject prompt;

    [Header("Settings")]
    [SerializeField] private float interactionDistance = 2f;

    private DrawerInteraction drawer;
    private bool tutorialFinished = false;

    private void Start()
    {
        drawer = GetComponent<DrawerInteraction>();

        if (prompt != null)
            prompt.SetActive(false);
    }

    private void Update()
    {
        if (player == null || prompt == null || tutorialFinished)
            return;

        // Once the drawer is opened, finish this tutorial step
        if (drawer != null && drawer.IsOpen())
        {
            tutorialFinished = true;
            prompt.SetActive(false);
            return;
        }

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        bool playerIsNear = distance <= interactionDistance;

        prompt.SetActive(playerIsNear);
    }
}
using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    [Header("Crosshair")]
    public GameObject crosshair;

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject failedPanel;
    public GameObject securityBreachPanel;

    public GameObject otherGameplayPanel;

    private void Update()
    {
        bool shouldShow = true;

        if (mainMenuPanel != null && mainMenuPanel.activeInHierarchy)
            shouldShow = false;

        if (failedPanel != null && failedPanel.activeInHierarchy)
            shouldShow = false;

        if (securityBreachPanel != null &&
            securityBreachPanel.activeInHierarchy)
            shouldShow = false;

        if (otherGameplayPanel != null &&
            otherGameplayPanel.activeInHierarchy)
            shouldShow = false;

        if (crosshair != null &&
            crosshair.activeSelf != shouldShow)
        {
            crosshair.SetActive(shouldShow);
        }
    }
}

using UnityEngine;

public class StartingPanelController : MonoBehaviour
{
    public GameObject startingPanel;
    public GameObject cluePanel;

    public void OnConfirmClicked()
    {
        if (startingPanel != null)
            startingPanel.SetActive(false);

        if (cluePanel != null)
            cluePanel.SetActive(true);
    }
}

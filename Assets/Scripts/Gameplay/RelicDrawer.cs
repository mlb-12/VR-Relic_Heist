using UnityEngine;

public class RelicDrawer : MonoBehaviour
{
    [Header("Relic")]
    public GameObject relic;

    private bool revealed = false;

    public void RevealRelic()
    {
        if (revealed)
            return;

        revealed = true;

        if (relic != null)
        {
            relic.SetActive(true);
        }

        Debug.Log("RELIC FOUND IN DRAWER!");
    }
}
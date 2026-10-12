using UnityEngine;

// Put this on an empty GameObject at each clue location (with a Box Collider, Is Trigger ticked).
[RequireComponent(typeof(Collider))]
public class ClueSpot : MonoBehaviour
{
    public ClueManager manager;
    public int spotIndex;                 // 0 = first location, 1 = second, and so on
    public string playerTag = "Player";

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (manager != null && other.CompareTag(playerTag)) manager.EnterSpot(spotIndex);
    }

    void OnTriggerExit(Collider other)
    {
        if (manager != null && other.CompareTag(playerTag)) manager.ExitSpot(spotIndex);
    }
}

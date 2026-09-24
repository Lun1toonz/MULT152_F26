using UnityEngine;

public class GrabObject : MonoBehaviour
{

    [Header("Item Information")]

    public string itemName = "New Item";

    [Header("Object Weight")]
    public float objectWeight = 10f;

    [Header("Attack Settings")]
    public bool canBeThrown = false;

    public bool playerInRange = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}

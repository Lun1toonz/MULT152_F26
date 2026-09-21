using UnityEngine;

public class PickUp : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Object Collected");
            Debug.Log("My First Debug Log");
            Destroy(gameObject);
        }
    }
}

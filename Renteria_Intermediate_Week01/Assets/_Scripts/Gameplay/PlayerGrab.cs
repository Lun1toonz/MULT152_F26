using System.Diagnostics;
using UnityEngine;

public class PlayerGrab : MonoBehaviour
{

public InputActionReference grabAction;

   public Transform holdPoint;
[HideInInspector]
   private GameObject heldObject;

[HideInInspector]
   public string carriedItemName = "Nothing";

[HideInInspector]

   public float carriedWeight = 0f;

   public GameObject HeldObject
    {
        get {return heldObject;}
    }

   void Update()
    {
        if (grabAction.action.triggered)
        {
            if (heldObject == null)
            {
                TryGrab();
            }
            else
            {
                DropObject();
            }
        }
    }

    void TryGrab()
    {
        Collider [] nearbyObjects = Physics.OverlapSphere(transform.position, 2f);

        foreach (Collider col in nearbyObjects)
        {

            GrabObject grabObject = col.GetComponent<GrabObject>();

             if (grabObject != null && grabObject.playerInRange)
             {

            heldObject = col.gameObject;

            GrabObject grabData = col.GetComponent<GrabObject>();
            carriedItemName = grabData.itemName;
            carriedWeight = grabData.itemWeight;

            Rigidbody rb = heldObject.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
            }
           
        }
        }
        void DropObject()

        {
            Rigidbody rb = heldObject.GetComponent<Rigidbody>();

            heldObject.transform.SetParent(null);
            if (rb != null)
            {
                rb.isKinematic = false;
            }
            heldobject = null;
            carriedItemName = "Nothing";
            carriedWeight = 0f;
        }

public void ReleaseHeldObject()
    {
        if (heldObject == null) return;

        heldObject.transform.SetParent(null);

        carriedItemName = "Nothing";
        carriedWeight = 0f;

        heldObject = null;
    }
    }
}
//Debug.Log("Press E to pick up the object");

//}
//private void OnTriggerExit(Collider other)
//{
    //if (other.CompareTag("Player")


   // {
   //     playerInRange = false;
  //      Debug.Log("Player Dropped Object")
  //  }
 //   )
//}//
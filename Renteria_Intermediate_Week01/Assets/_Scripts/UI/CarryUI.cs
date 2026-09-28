using UnityEngine;
using TMPro;
public class CarryUI : MonoBehaviour
{
   public PlayerGrab playerGrab;

   public TextMeshProUGUI carriedInfoText;

   public PlayerJump playerJump;

   void Update()
    {
        carriedInfoText.text = "Carrying: " +playerGrab.carriedItemName + 
        " \nWeight: " +playerGrab.carriedWeight + "\nJump Force: " +playerJump.CurrentJumpForce.ToString("F1");
    }
}

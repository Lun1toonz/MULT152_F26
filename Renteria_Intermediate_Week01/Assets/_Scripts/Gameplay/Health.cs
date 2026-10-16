using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
   public Slider healthSlider;
   public int maxHealth = 100;
   public int currentHealth;
   

   void Start()
   {
      currentHealth = maxHealth;
      healthSlider.maxValue = maxHealth;
      healthSlider.value = currentHealth;
   }

public void TakeDamage(int damageAmount)
{
    currentHealth -= damageAmount;
    healthSlider.value = currentHealth;
  
   if (currentHealth <= 0)
   {
      Death(); 
      
    //Debug.Log(
     //   gameObject.name +
     //   " Health: " +
    //    currentHealth);
}


   void Death()
   {
      Debug.Log(gameObject.name + " died");
      Destroy(gameObject);
   }
}
}

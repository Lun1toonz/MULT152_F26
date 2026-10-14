using UnityEngine;

public class Health : MonoBehaviour
{
   public int maxHealth = 100;
   public int currentHealth;

   void Start()
   {
      currentHealth = maxHealth;
   }

   
public void TakeDamage(int damageAmount)
{
    currentHealth -= damageAmount;

    Debug.Log(
        gameObject.name +
        " Health: " +
        currentHealth);
}

   void Update()
   {
      if (currentHealth <= 0 )
      {
         Death();
      }
   }

   void Death()
   {
      Destroy(gameObject);
      Debug.Log(gameObject.name + " defeated");
   }
}

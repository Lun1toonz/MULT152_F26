using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{
   [Header("Health Bar")]
   public Slider healthSlider;
   public Image healthFill;

   [Header("Health Text")]
   public TMP_Text healthText;

   [Header("Health Settings")]
   public HealthConfig config;
   public int maxHealth = 100;
   public int currentHealth;
   

   void Start()
   {
       // Health Configuration
        if (config != null)
        {
            maxHealth = config.maxHealth;
        }
        else
        {
            Debug.LogWarning(gameObject.name + " has no HealthConfig assigned.");
            maxHealth = 100;
        }

      currentHealth = maxHealth;
      healthSlider.maxValue = maxHealth;
      healthSlider.value = currentHealth;

      healthFill.color = Color.green;
      UpdateHealthUI();
   }

public void TakeDamage(int damage)
{
    currentHealth -= damage;

    currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

   // Debug.Log(gameObject.name + " Health: " + currentHealth);

   UpdateHealthUI();
  
   if (currentHealth <= 0)
   {
      Death(); 
   }
}

public void Heal(int amount)
    {
        currentHealth += amount;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();
    }
private void UpdateHealthUI()
   {
      healthSlider.value = currentHealth;
      healthText.text = "HP " + currentHealth + " / " + maxHealth;
      healthFill.color = Color.Lerp(Color.red, Color.green, currentHealth / (float)maxHealth);
   }

void Death()
   {
      Debug.Log(gameObject.name + " died");
      GameManager.Instance.GameOver();
      //Destroy(gameObject);
   }
   }


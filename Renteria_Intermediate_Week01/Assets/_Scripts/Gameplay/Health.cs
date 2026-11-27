using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{
    public System.Action<int> OnHealthChanged;
    [Header("Health Bar")]
    public Slider healthSlider;
    public Image healthFill;

    [Header("Health Text")]
    public TMP_Text healthText;

    [Header("Health Setting")]
    public int maxHealth = 100;
    public int currentHealth;

    public int CurrentHealth => currentHealth;

    [Header("Damage")]
    [SerializeField]
    private PlayerMeshFlash playerMeshFlash;
    [SerializeField] private PlayerDamageEffects damageEffects;

    void Awake()
    {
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
        damageEffects.ShowDamageFlash();

         if (playerMeshFlash != null)
        {
            playerMeshFlash.Flash();
        }

        UpdateHealthUI();

        OnHealthChanged?.Invoke(currentHealth);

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

        OnHealthChanged?.Invoke(currentHealth);
    }

    public void SetHealth(int value)
    {
        currentHealth = Mathf.Clamp(value, 0, maxHealth);

        UpdateHealthUI();

        OnHealthChanged?.Invoke(currentHealth);
    }

    private void UpdateHealthUI()
    {
        healthSlider.value = currentHealth;

        healthText.text = "HP " + currentHealth + " / " + maxHealth;

        healthFill.color = Color.Lerp(Color.red, Color.green, currentHealth/(float)maxHealth);

        if (currentHealth < 30)
        {
            healthText.color = Color.red;
        }
        else
        {
            healthText.color = Color.white;
        }
    }

    void Death()
    {
        Debug.Log(gameObject.name + " died");
        GameManager.Instance.GameOver();
        //Destroy(gameObject);
    }
}


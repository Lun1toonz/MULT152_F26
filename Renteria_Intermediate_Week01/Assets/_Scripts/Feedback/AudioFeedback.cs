using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioFeedback : MonoBehaviour
{
    [Header("References")]
    public Health health;
    public EnemyHealth enemyHealth;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip damageClip;
    public AudioClip deathClip;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        if (health == null)
        {
            health = GetComponent<Health>();
        }
         if (enemyHealth == null)
        {
            enemyHealth = GetComponent<EnemyHealth>();
        }
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnHealthChanged += OnHealthChanged;
        }
        else if (enemyHealth != null)
        {
            enemyHealth.OnHealthChanged += OnHealthChanged;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnHealthChanged -= OnHealthChanged;
        }
        else if (enemyHealth != null)
       {
           enemyHealth.OnHealthChanged -= OnHealthChanged;
       }
    }

    private void OnHealthChanged(int currentHealth)
    {
        if (currentHealth > 0)
        {
            if (damageClip != null)
            {
                audioSource.PlayOneShot(damageClip);
            }
        }
        else
        {
            if (deathClip != null)
            {
                audioSource.PlayOneShot(deathClip);
            }
        }
    }
}

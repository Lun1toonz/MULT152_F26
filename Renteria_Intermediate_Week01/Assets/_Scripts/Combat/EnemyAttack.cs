using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Configuration")]
    public AttackConfig config;
    private float lastAttackTime;
    private Transform player; 
    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }
    private void Update()
    {
        // Attack Configuration
        if (config == null || player == null)
            return;
            
        if (Time.time < lastAttackTime + config.cooldown)
            return;
        
        float distance =
            Vector3.Distance(
                transform.position,
                player.position);

         if (distance <= config.range)

        {
            Health health =
                player.GetComponent<Health>();

            if (health == null)
                return;

            health.TakeDamage(config.damage);
            lastAttackTime = Time.time;

            Debug.Log("Player Hit");
        }
    }

    private void OnDrawGizmosSelected()
{
     if (config == null)
            return;

    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(
        transform.position,
        config.range);
}

}

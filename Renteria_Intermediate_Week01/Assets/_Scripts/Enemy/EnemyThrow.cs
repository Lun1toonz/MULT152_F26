using UnityEngine;
using UnityEngine.Rendering;

public class EnemyThrow : MonoBehaviour
{
    [Header("Connection")] //WE CAN CALL IT WTVR
    public Transform player;

    public GameObject projectilePrefab;
    public Transform throwPoint;

    [Header("Settings")]
    public float throwForce = 15f;
    public float attackRange = 8f;
    public float attackCooldown = 2f;

    private float timer;

    void Update()
    {

      //  if (player == null)
   // return;

        timer += Time.deltaTime;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange && timer >= attackCooldown)
        {
            ThrowProjectile();

            timer = 0f;
        }
    }

    void ThrowProjectile()
    {
        GameObject projectile = Instantiate(projectilePrefab, throwPoint.position, Quaternion.identity);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        Vector3 direction = (player.position - throwPoint.position).normalized; //AIMBOT

        rb.AddForce(direction*throwForce, ForceMode.Impulse);
    }
}

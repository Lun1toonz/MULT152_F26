using UnityEngine;

public class EnemySpawnPoint : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float spawnRadius = 4f;

    [Header("Raycast Settings")]
    public float rayCastHeight = 10f;
    public float rayCastDistance = 20f;

    // Random Spawn Position
    public Vector3 GetSpawnPosition()
    {
        Vector2 circle = Random.insideUnitCircle * spawnRadius;
        Vector3 position = transform.position + new Vector3(circle.x, 0f, circle.y);

        Ray ray = new Ray(position + Vector3.up * rayCastHeight, Vector3.down);
        // Raycast only against the Ground layer
    if (Physics.Raycast(ray, out RaycastHit hit, rayCastDistance, LayerMask.GetMask("Ground")))
    {
    position.y = hit.point.y;
    }

        return position;
    }

 // Visualize Spawn Area
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}

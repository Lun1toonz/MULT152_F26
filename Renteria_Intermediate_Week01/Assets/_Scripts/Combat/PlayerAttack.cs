using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAttack : MonoBehaviour
{
    public int damage = 20;
    public float attackRange = 2f;
    public float attackCooldown = 0.5f;
    public InputActionReference attackAction;
    private float lastAttackTime;
    private bool attackPressed;

    
private void OnEnable()
{
    if (attackAction == null || attackAction.action == null)
        return;

    attackAction.action.performed += OnAttack;
    attackAction.action.Enable();
}

private void OnDisable()
{
    if (attackAction == null || attackAction.action == null)
        return;

    attackAction.action.performed -= OnAttack;
    attackAction.action.Disable();
}

    public void OnAttack(InputAction.CallbackContext context)
{
    if (context.performed)
    {
        attackPressed = true;
    }
}
    private void Update()
    {
        if (!attackPressed)
            return;
        attackPressed = false;
        if (Time.time < lastAttackTime + attackCooldown)
            return;
        Collider[] hits =
            Physics.OverlapSphere(
                transform.position,
                attackRange);
        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Enemy"))
                continue;
            EnemyHealth health =
                hit.GetComponent<EnemyHealth>();
            if (health == null)
                continue;
            health.TakeDamage(damage);
            lastAttackTime = Time.time;
            Debug.Log("Enemy Hit");
            break;
        }
    }
}



using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [Header("Component References")]
    public Animator animator;
    public PlayerMovement movement;
    public PlayerJump playerJump;
    public PlayerTargeting targeting;

    [Header("Animation Settings")]
    public float maxMoveSpeed = 8f;

    private Vector3 lastPosition;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        // Calculate horizontal speed
        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;
        velocity.y = 0;

        // Normalize speed for the Blend Tree
        float speed = Mathf.Clamp01(velocity.magnitude / maxMoveSpeed);

        // Update Animator Parameters
        animator.SetFloat("Speed", speed);
        animator.SetBool("Grounded", playerJump.IsGrounded);
        animator.SetBool("LockedOn", targeting.IsLockedOn);

        lastPosition = transform.position;
    }

    public void PlayThrow()
    {
        animator.SetTrigger("Throw");
    }
}


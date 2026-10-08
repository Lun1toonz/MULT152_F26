using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public InputActionReference moveAction;

    public PlayerTargeting playerTargeting;

    private void OnEnable()
    {
        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
    }

    void Update()
    {
        Vector2 move = moveAction.action.ReadValue<Vector2>();

        float horizontal = move.x;
        float vertical = move.y;

        Vector3 movement =
            new Vector3(horizontal, 0f, vertical);

        transform.Translate(movement * moveSpeed * Time.deltaTime); 
        //Debug.Log("Move: " + move + "| Player Position: " + transform.position);
        if (playerTargeting.IsLockedOn && playerTargeting.LockedTarget != null)
        {
            Vector3 direction = playerTargeting.LockedTarget.transform.position - transform.position;
            direction.y = 0f; // Keep the player upright
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 8f * Time.deltaTime);
        }
    }
}

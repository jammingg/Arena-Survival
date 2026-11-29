using UnityEngine;

// handle player's physicalmovement
// require to have Rigidbody
[RequireComponent(typeof(Rigidbody))]
public class PlayerMotor : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private float jumpForce = 1.0f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody _rb;
    public bool IsGrounded => CheckGrounded();

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.freezeRotation = true;
    }

    public void Move(Vector2 input)
    {
        // movement. keeping the vertical velocity as the same
        // make sure the diagonal movement is also at same speed
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        Vector3 targetVelocity = direction * moveSpeed;
        targetVelocity.y = _rb.linearVelocity.y;
        _rb.linearVelocity = targetVelocity;

    }

    public void Jump()
    {
        if(CheckGrounded()) _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private bool CheckGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
    }

    public void Stop()
    {
        _rb.linearVelocity = Vector3.zero;
    }
}

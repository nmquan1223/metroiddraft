using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public PlayerInput playerInput;

    [Header ("Movement")]
    public float speed;
    public float jumpForce;

    [Header ("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    private bool isGrounded;

    public Vector2 moveInput;
    public int facingDirection = 1;

    void Update() {
        CheckGrounded();
        Flip();
    }

    void FixedUpdate() {
        float targetSpeed = speed * moveInput.x;
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
    }

    public void OnMove(InputValue value) {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value) {
        if(value.isPressed && isGrounded) {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    void Flip() {
        if (moveInput.x > 0.1f) {
            facingDirection = 1;
        }
        else if (moveInput.x < -0.1f) {
            facingDirection = -1;
        }
        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    void CheckGrounded() {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
}

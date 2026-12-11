using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public PlayerInput playerInput;

    public float speed;
    public Vector2 moveInput;
    public int facingDirection = 1;

    void Update() {
        Flip();
    }

    void FixedUpdate() {
        float targetSpeed = speed * moveInput.x;
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
    }

    public void OnMove(InputValue value) {
        moveInput = value.Get<Vector2>();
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
}

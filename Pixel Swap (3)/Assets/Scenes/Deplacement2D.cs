using UnityEngine;
using UnityEngine.InputSystem;

public class Deplacement2D : MonoBehaviour
{
    public Rigidbody2D rb;
    public float jumpForce = 9.6f;
    public bool isGrounded = true;
    public int jumpCount;
    public float dashForce = 16.8f;
    public float moveSpeed = 5f;
    public float direction = 1f;
    private bool isDashing = false;
    public float dashDuration = 0.2f;
    private bool isTouchingWall = false;
    private float wallDirection;
    public float wallJumpForce;
    private bool isWallJumping = false;
    public float wallJumpDuration = 0.2f;

    public event System.Action Dashed;

    private float movement;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            movement = 0f;
            return;
        }

        bool right = keyboard.dKey.isPressed;
        bool left = keyboard.aKey.isPressed;
        movement = (right ? 1f : 0f) - (left ? 1f : 0f);

        if (movement != 0f)
        {
            direction = movement;
        }

        ApplyActions(
            keyboard.spaceKey.wasPressedThisFrame,
            keyboard.leftShiftKey.wasPressedThisFrame
        );
    }

    private void ApplyActions(bool jumpPressed, bool dashPressed)
    {
        // Saut + double saut
        if (jumpPressed && jumpCount < 2 && !isTouchingWall)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            jumpCount++;
        }
            if (jumpPressed && isTouchingWall && wallDirection < 0)
            {
                Debug.Log("WALL JUMP !");
                isWallJumping = true;
                StartCoroutine(StopWallJump());
                rb.linearVelocity = new Vector2(wallDirection * wallJumpForce, jumpForce);
                isTouchingWall = false;
            }

        if (jumpPressed && isTouchingWall && wallDirection > 0)
        {
            isWallJumping = true;
            StartCoroutine(StopWallJump());
            rb.linearVelocity = new Vector2(wallDirection * wallJumpForce, jumpForce);
            isTouchingWall = false;
        }

        // Dash
        if (dashPressed)
        {
            isDashing = true;
            rb.linearVelocity = new Vector2(direction * dashForce, rb.linearVelocity.y);
            StartCoroutine(StopDash());
            Dashed?.Invoke();
        }
    }

    private System.Collections.IEnumerator StopDash()
    {
        yield return new WaitForSeconds(dashDuration);
        isDashing = false;
    }

    private System.Collections.IEnumerator StopWallJump()
    {
        yield return new WaitForSeconds(wallJumpDuration);
        isWallJumping = false;
    }

    private void FixedUpdate()
    {
        // Déplacement gauche / droite
        if (isDashing || isWallJumping)
            return;

        rb.linearVelocity = new Vector2(movement * moveSpeed,rb.linearVelocity.y);
    }

    private void OnDisable()
    {
        movement = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ground"))
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (Mathf.Abs(collision.GetContact(i).normal.x) > 0.5f)
            {
                isTouchingWall = true;
                Debug.Log("MUR DETECTE");
                wallDirection = collision.GetContact(i).normal.x;
                Debug.Log("Wall Direction : " + wallDirection);
            }
            if (collision.GetContact(i).normal.y <= .5f)
                continue;

            isGrounded = true;
            jumpCount = 0;
            return;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {

        isTouchingWall = false;
    }
}

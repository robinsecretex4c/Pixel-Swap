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
        if (jumpPressed && jumpCount < 2)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            jumpCount++;
        }

        // Dash
        if (dashPressed)
        {
            rb.AddForce(
                Vector2.right * direction * dashForce,
                ForceMode2D.Impulse
            );
            Dashed?.Invoke();
        }
    }

    private void FixedUpdate()
    {
        // Déplacement gauche / droite
        rb.linearVelocity = new Vector2(
            movement * moveSpeed,
            rb.linearVelocity.y
        );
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
            if (collision.GetContact(i).normal.y <= .5f)
                continue;

            isGrounded = true;
            jumpCount = 0;
            return;
        }
    }
}

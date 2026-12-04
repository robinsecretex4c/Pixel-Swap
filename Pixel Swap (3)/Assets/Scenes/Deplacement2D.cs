using PixelSwap;
using UnityEngine;
using UnityEngine.InputSystem;

public class Deplacement2D : MonoBehaviour
{
    public float Speed;
    public float Jumpforce;
    public Rigidbody2D rb;
    public InputActionReference move;
    public InputActionReference jump;
    public Vector2 _moveDirection;
    public Vector2 JumpDirection;

    [SerializeField] private float jumpSpeed = 9.6f;
    [SerializeField] private float doubleJumpSpeed = 8.6f;
    [SerializeField] private float dashSpeed = 16.8f;
    [SerializeField] private float dashDuration = 0.22f;

    private readonly ContactPoint2D[] contacts = new ContactPoint2D[16];
    private float facing = 1f;
    private float lastGrounded = float.NegativeInfinity;
    private float jumpBufferedUntil = float.NegativeInfinity;
    private float dashUntil;
    private float normalGravity;
    private bool dashQueued;
    private bool isDashing;
    private bool airJumpAvailable = true;
    private bool dashAvailable = true;

    private void Update()
    {
        _moveDirection = move.action.ReadValue<Vector2>();
        JumpDirection = jump.action.ReadValue<Vector2>();

        if (!isDashing && Mathf.Abs(_moveDirection.x) > 0.05f)
            facing = Mathf.Sign(_moveDirection.x);
        if (jump.action.WasPressedThisFrame() || SwapInput.JumpPressed)
            jumpBufferedUntil = Time.time + 0.13f;
        dashQueued |= SwapInput.DashPressed;
    }

    private void FixedUpdate()
    {
        float now = Time.time;
        if (isDashing && now >= dashUntil)
            EndDash();

        if (!isDashing && rb.linearVelocityY <= 0.1f && HasGroundContact())
        {
            lastGrounded = now;
            airJumpAvailable = true;
            dashAvailable = true;
        }

        if (dashQueued && dashAvailable && !isDashing)
        {
            dashAvailable = false;
            isDashing = true;
            dashUntil = now + dashDuration;
            normalGravity = rb.gravityScale;
            rb.gravityScale = 0f;
        }
        dashQueued = false;

        if (isDashing)
        {
            rb.linearVelocity = new Vector2(facing * dashSpeed, 0f);
            return;
        }

        bool groundJump = now <= lastGrounded + 0.085f;
        if (now <= jumpBufferedUntil && (groundJump || airJumpAvailable))
        {
            // Keep the existing scene's jump strength as a tuning multiplier.
            rb.linearVelocityY = (groundJump ? jumpSpeed : doubleJumpSpeed) * (Jumpforce / 30f);
            if (!groundJump)
                airJumpAvailable = false;
            lastGrounded = jumpBufferedUntil = float.NegativeInfinity;
        }

        rb.AddForce(Vector2.right * (_moveDirection.x * Speed));
    }

    private bool HasGroundContact()
    {
        int count = rb.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f)
                return true;
        }
        return false;
    }

    private void OnDisable()
    {
        if (isDashing)
            EndDash();
    }

    private void EndDash()
    {
        rb.gravityScale = normalGravity;
        rb.linearVelocityX = 0f;
        isDashing = false;
    }
}

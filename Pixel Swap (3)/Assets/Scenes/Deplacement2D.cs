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

    private void Update()
    {
        _moveDirection = move.action.ReadValue<Vector2>();
        JumpDirection = jump.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.AddForce(new Vector2(_moveDirection.x * Speed, JumpDirection.y * Jumpforce));
    }
}
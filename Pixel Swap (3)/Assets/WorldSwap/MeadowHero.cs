using UnityEngine;

namespace PixelSwap
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class MeadowHero : SwapHero
    {
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Sprite profile;
        [SerializeField] private Sprite front;

        private Rigidbody2D body;
        private float horizontal;
        private float bufferedUntil;
        private float lastGrounded;
        private float stride;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<Rigidbody2D>();
            bufferedUntil = lastGrounded = float.NegativeInfinity;
        }

        private void Update()
        {
            if (IsTransitioning)
                return;
            horizontal = SwapInput.Move().x;
            if (SwapInput.JumpPressed) bufferedUntil = Time.time + .12f;
            if (SwapInput.ResetPressed || body.position.y < -6f)
            {
                body.position = Spawn;
                body.linearVelocity = Vector2.zero;
                bufferedUntil = lastGrounded = float.NegativeInfinity;
                return;
            }

            bool walking = Mathf.Abs(horizontal) > .05f;
            if (walking) sprite.flipX = horizontal < 0f;
            sprite.sprite = profile;
            stride += Time.deltaTime * (walking ? 15f : 5f);
            bool onGround = Time.time - lastGrounded < .08f;
            float yaw = walking && onGround ? Mathf.Sin(stride) * 4f : 0f;
            Visual.localRotation = Quaternion.Euler(0f, 0f, yaw);
        }

        private void FixedUpdate()
        {
            if (IsTransitioning)
                return;
            Vector2 floor = body.position + Vector2.up * .05f;
            bool grounded = Physics2D.Raycast(floor + Vector2.left * .24f, Vector2.down, .13f, 1).collider != null ||
                Physics2D.Raycast(floor + Vector2.right * .24f, Vector2.down, .13f, 1).collider != null;
            Vector2 speed = body.linearVelocity;
            if (grounded && speed.y <= .1f)
                lastGrounded = Time.time;

            if (Time.time <= bufferedUntil && Time.time <= lastGrounded + .09f)
            {
                speed.y = 10.1f;
                bufferedUntil = lastGrounded = float.NegativeInfinity;
            }

            speed.x = horizontal * 6.7f;
            body.linearVelocity = speed;
        }

        protected override void FacePortal(Vector3 doorway)
        {
            sprite.sprite = front;
            sprite.flipX = false;
            Visual.localRotation = Quaternion.identity;
        }

        protected override void OnArrivalComplete()
        {
            sprite.sprite = profile;
        }

        protected override void SetPhysicsActive(bool active)
        {
            if (active) body.position = transform.position;
            body.linearVelocity = Vector2.zero;
            body.simulated = active;
            if (!active && front != null)
            {
                sprite.sprite = front;
                sprite.flipX = false;
            }
        }
    }
}

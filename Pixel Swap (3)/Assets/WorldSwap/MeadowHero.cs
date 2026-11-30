using UnityEngine;

namespace PixelSwap
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class MeadowHero : SwapHero
    {
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Texture2D animationAtlas;

        private Rigidbody2D body;
        private float horizontal;
        private float bufferedUntil;
        private float groundedUntil;
        private float dashUntil;
        private float hitUntil;
        private float nextStep;
        private float nextTrail;
        private float dashDirection;
        private int jumps;
        private bool canDash;
        private bool wasGrounded;
        private bool airborne;
        private bool dashQueued;

        public override bool FlatWorld => true;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<Rigidbody2D>();
            SetupLook(sprite, animationAtlas);
            ResetMotor();
        }

        private void Update()
        {
            if (IsTransitioning || IsRecovering) return;
            if (SwapInput.ResetPressed || body.position.y < -6f)
            {
                Recover();
                return;
            }

            horizontal = SwapInput.Move().x;
            if (Mathf.Abs(horizontal) > .05f && Time.time >= dashUntil)
                FaceRight = horizontal > 0f;
            if (SwapInput.JumpPressed) bufferedUntil = Time.time + .13f;
            if (SwapInput.DashPressed) dashQueued = true;
        }

        private void FixedUpdate()
        {
            if (IsTransitioning || IsRecovering) return;

            float now = Time.time;
            Vector2 previous = body.linearVelocity;
            Vector2 feet = body.position + Vector2.up * .05f;
            bool grounded = previous.y <= .1f &&
                (Physics2D.Raycast(feet + Vector2.left * .25f, Vector2.down, .14f, 1).collider != null ||
                 Physics2D.Raycast(feet + Vector2.right * .25f, Vector2.down, .14f, 1).collider != null);

            if (grounded)
            {
                groundedUntil = now + .085f;
                jumps = 0;
                if (now >= dashUntil) canDash = true;
                if (!wasGrounded && airborne)
                {
                    Pose(HeroAction.Land, .19f);
                    Feedback.Play(GameCue.Land, transform.position);
                }
                airborne = false;
            }
            else
                airborne = true;
            wasGrounded = grounded;

            if (now < hitUntil)
                return;

            if (dashQueued)
            {
                dashQueued = false;
                if (canDash && now >= dashUntil)
                {
                    canDash = false;
                    dashDirection = FaceRight ? 1f : -1f;
                    dashUntil = now + .22f;
                    nextTrail = 0f;
                    Pose(HeroAction.Dash, .24f);
                    Feedback.Play(GameCue.Dash, transform.position + Vector3.up * .65f, Vector3.right * dashDirection);
                }
            }

            if (now < dashUntil)
            {
                body.gravityScale = 0f;
                body.linearVelocity = new Vector2(dashDirection * 16.8f, 0f);
                if (now >= nextTrail)
                {
                    nextTrail = now + .04f;
                    Feedback.Trail(transform.position + Vector3.up * .73f);
                }
                return;
            }

            body.gravityScale = 2.45f;
            if (now <= bufferedUntil && (now <= groundedUntil || jumps < 2))
            {
                bool groundLeap = now <= groundedUntil;
                jumps = groundLeap ? 1 : 2;
                bufferedUntil = groundedUntil = float.NegativeInfinity;
                previous.y = groundLeap ? 9.6f : 8.6f;
                grounded = false;
                airborne = true;
                wasGrounded = false;
                Pose(groundLeap ? HeroAction.Jump : HeroAction.DoubleJump, groundLeap ? .20f : .61f);
                Feedback.Play(groundLeap ? GameCue.Jump : GameCue.DoubleJump, transform.position + Vector3.up * .15f);
            }

            previous.x = horizontal * 6.7f;
            body.linearVelocity = previous;
            if (grounded && Mathf.Abs(horizontal) > .2f && now >= nextStep)
            {
                nextStep = now + .25f;
                Feedback.Play(GameCue.Step, transform.position);
            }
            AnimateMovement(Mathf.Abs(previous.x), previous.y, grounded);
        }

        protected override void FacePortal(Vector3 doorway) { FaceRight = doorway.x > transform.position.x; }

        protected override void ApplyHit(Vector3 direction)
        {
            dashUntil = 0f;
            hitUntil = Time.time + .19f;
            body.gravityScale = 2.45f;
            body.linearVelocity = new Vector2(direction.x >= 0f ? 5.2f : -5.2f, 4.1f);
        }

        protected override void ResetMotor()
        {
            jumps = 0;
            canDash = true;
            dashQueued = false;
            wasGrounded = false;
            airborne = false;
            hitUntil = dashUntil = 0f;
            bufferedUntil = groundedUntil = float.NegativeInfinity;
            body.gravityScale = 2.45f;
        }

        protected override void SetPhysicsActive(bool active)
        {
            if (active) body.position = transform.position;
            body.linearVelocity = Vector2.zero;
            body.simulated = active;
        }
    }
}

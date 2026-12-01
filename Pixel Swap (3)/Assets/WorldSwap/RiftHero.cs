using UnityEngine;

namespace PixelSwap
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class RiftHero : SwapHero
    {
        [SerializeField] private RiftHeroCamera followCamera;
        [SerializeField] private Material mobMaterial;
        [SerializeField] private TextAsset poses;

        private CharacterController controller;
        private float vertical;
        private float groundedUntil;
        private float bufferedUntil;
        private float dashUntil;
        private float nextTrail;
        private float nextStep;
        private float hitUntil;
        private float hitSpeed;
        private int dashFrame = -1;
        private int jumps;
        private bool canDash;
        private bool wasGrounded;
        private Vector3 dashDirection;
        private Vector3 dashStart;
        private Vector3 hitDirection;

        public override bool FlatWorld => false;
        internal bool TryGetDashSegment(out Vector3 from, out Vector3 to)
        {
            from = dashStart;
            to = transform.position;
            return dashFrame == Time.frameCount && (to - from).sqrMagnitude > .0001f;
        }

        protected override void Awake()
        {
            base.Awake();
            controller = GetComponent<CharacterController>();
            SetupLook(poses, mobMaterial);
            ResetMotor();
        }

        private void Update()
        {
            if (IsTransitioning || IsRecovering) return;
            if (transform.position.y < -2.35f || SwapInput.ResetPressed)
            {
                Recover();
                return;
            }

            float now = Time.time;
            float dt = Time.deltaTime;
            bool grounded = controller.isGrounded && vertical <= .1f;
            if (grounded)
            {
                if (!wasGrounded && vertical < -3f)
                {
                    Pose(HeroAction.Land, .18f);
                    Feedback.Play(GameCue.Land, transform.position);
                }
                jumps = 0;
                groundedUntil = now + .085f;
                if (now >= dashUntil) canDash = true;
            }
            wasGrounded = grounded;

            if (SwapInput.JumpPressed) bufferedUntil = now + .13f;
            Vector2 input = SwapInput.Move();
            Quaternion rotation = Quaternion.Euler(0f, followCamera.Yaw, 0f);
            Vector3 movement = rotation * new Vector3(input.x, 0f, input.y);
            if (now < hitUntil)
            {
                vertical -= 23f * dt;
                controller.Move((hitDirection * hitSpeed + Vector3.up * vertical) * dt);
                return;
            }

            if (SwapInput.DashPressed && canDash && now >= dashUntil)
            {
                canDash = false;
                dashDirection = movement.sqrMagnitude > .02f ? movement.normalized : Visual.forward;
                dashUntil = now + .23f;
                nextTrail = 0f;
                vertical = 0f;
                Pose(HeroAction.Dash, .26f);
                Feedback.Play(GameCue.Dash, transform.position + Vector3.up * .7f, dashDirection);
            }

            if (now < dashUntil)
            {
                Visual.rotation = Quaternion.LookRotation(dashDirection);
                dashStart = transform.position;
                dashFrame = Time.frameCount;
                controller.Move(dashDirection * (16.8f * dt) + Vector3.down * (.45f * dt));
                if (now >= nextTrail)
                {
                    nextTrail = now + .04f;
                    Feedback.Trail(transform.position + Vector3.up * .76f);
                }
                return;
            }

            if (movement.sqrMagnitude > .004f)
                Visual.rotation = Quaternion.RotateTowards(Visual.rotation, Quaternion.LookRotation(movement), 720f * dt);
            if (grounded) vertical = -2f;
            if (now <= bufferedUntil && (now <= groundedUntil || jumps < 2))
            {
                bool groundLeap = now <= groundedUntil;
                jumps = groundLeap ? 1 : 2;
                vertical = groundLeap ? 9.4f : 8.3f;
                bufferedUntil = groundedUntil = float.NegativeInfinity;
                grounded = false;
                Pose(groundLeap ? HeroAction.Jump : HeroAction.DoubleJump, groundLeap ? .20f : .61f);
                Feedback.Play(groundLeap ? GameCue.Jump : GameCue.DoubleJump, transform.position + Vector3.up * .15f);
            }

            vertical -= 23f * dt;
            CollisionFlags collision = controller.Move((movement * 6.6f + Vector3.up * vertical) * dt);
            if ((collision & CollisionFlags.Above) != 0 && vertical > 0f) vertical = 0f;
            if (grounded && movement.sqrMagnitude > .04f && now >= nextStep)
            {
                nextStep = now + .25f;
                Feedback.Play(GameCue.Step, transform.position);
            }
            AnimateMovement(movement.magnitude, vertical, grounded);
        }

        protected override void FacePortal(Vector3 doorway)
        {
            Vector3 direction = doorway - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > .001f)
                Visual.rotation = Quaternion.LookRotation(direction);
        }

        internal void ReboundFromBoss(Vector3 impact, Vector3 outward)
        {
            controller.Move(impact - transform.position);
            StartRecoil(outward, 10.8f, .24f, 4.7f);
            groundedUntil = bufferedUntil = float.NegativeInfinity;
            Pose(HeroAction.Hurt, .34f);
        }

        protected override void ApplyHit(Vector3 direction) => StartRecoil(direction, 5.2f, .19f, 4.1f);

        private void StartRecoil(Vector3 direction, float speed, float duration, float lift)
        {
            dashUntil = 0f;
            dashFrame = -1;
            hitDirection = direction;
            hitSpeed = speed;
            hitUntil = Time.time + duration;
            vertical = lift;
        }

        protected override void ResetMotor()
        {
            vertical = 0f;
            dashFrame = -1;
            canDash = true;
            jumps = 0;
            wasGrounded = false;
            dashUntil = hitUntil = 0f;
            bufferedUntil = groundedUntil = float.NegativeInfinity;
        }

        protected override void SetPhysicsActive(bool active)
        {
            vertical = 0f;
            controller.enabled = active;
        }
    }
}

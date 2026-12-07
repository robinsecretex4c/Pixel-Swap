using UnityEngine;

namespace PixelSwap
{
    // Adapts the existing 2D motor to the shared hero poses and portal transition.
    public sealed class MeadowHeroAnimation : SwapHero
    {
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Texture2D atlas;
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Deplacement2D motor;
        private readonly ContactPoint2D[] contacts = new ContactPoint2D[12];
        private Vector2 previousVelocity;
        private bool grounded;
        private int jumps;
        public override bool FlatWorld => true;
        protected override bool UsesSharedDamage => false;

        protected override void Awake()
        {
            base.Awake();
            SetupLook(sprite, atlas);
            FaceRight = true;
        }

        private void OnEnable() => motor.Dashed += PlayDash;
        private void OnDisable() => motor.Dashed -= PlayDash;

        private void PlayDash()
        {
            FaceRight = motor.direction > 0;
            Pose(HeroAction.Dash, .24f);
        }

        private void FixedUpdate()
        {
            if (IsTransitioning || IsRecovering) return;
            Vector2 velocity = body.linearVelocity;
            bool onFloor = false;
            int count = body.GetContacts(contacts);
            for (int i = 0; i < count; i++)
                onFloor |= contacts[i].normal.y > .5f;

            if (Mathf.Abs(velocity.x) > .3f)
                FaceRight = velocity.x > 0;
            if (velocity.y > 2f && velocity.y - previousVelocity.y > 3f)
            {
                jumps++;
                Pose(jumps == 1 ? HeroAction.Jump : HeroAction.DoubleJump, .24f);
            }
            else if (onFloor && !grounded && previousVelocity.y < -.5f)
                Pose(HeroAction.Land, .16f);

            if (onFloor && velocity.y <= .1f)
                jumps = 0;

            AnimateMovement(Mathf.Abs(velocity.x), velocity.y, onFloor);
            previousVelocity = velocity;
            grounded = onFloor;
        }

        protected override void FacePortal(Vector3 doorway) => FaceRight = doorway.x > transform.position.x;

        protected override void SetPhysicsActive(bool active)
        {
            motor.enabled = active;
            if (active) body.position = transform.position;
            body.linearVelocity = Vector2.zero;
            body.simulated = active;
        }

        protected override void ResetMotor()
        {
            jumps = 0;
            grounded = false;
            previousVelocity = Vector2.zero;
        }

        protected override void ApplyHit(Vector3 direction) { }
    }
}


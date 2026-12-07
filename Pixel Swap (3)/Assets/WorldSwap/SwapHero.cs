using System.Collections;
using UnityEngine;

namespace PixelSwap
{
    public abstract class SwapHero : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private Transform arrivalOrigin;
        [SerializeField] private Transform arrivalPoint;
        [SerializeField] private Transform finishArrivalPoint;

        private Vector3 spawn;
        private Vector3 visualScale;
        private Quaternion initialHeading;
        private HeroLook look;
        private HeroAction action;
        private float actionSince;
        private float lockUntil;
        private float immuneUntil;
        private Coroutine recovery;
        private static int hearts = 3;

        public static SwapHero Current { get; private set; }
        public const int MaxHearts = 3;
        internal static bool RiftCleared { get; set; }
        public int Hearts => hearts;
        public bool IsTransitioning { get; private set; }
        internal bool CanEnterPortal => !IsTransitioning && !IsRecovering;
        public abstract bool FlatWorld { get; }
        protected virtual bool UsesSharedDamage => true;
        protected Transform Visual => visual;
        protected Vector3 Spawn => spawn;
        protected bool FaceRight { get; set; }
        protected bool IsRecovering => recovery != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetRun()
        {
            hearts = MaxHearts;
            RiftCleared = false;
            Current = null;
        }

        protected virtual void Awake()
        {
            Current = this;
            spawn = transform.position;
            visualScale = visual.localScale;
            initialHeading = visual.localRotation;
        }

        protected void SetupLook(SpriteRenderer renderer, Texture2D atlas) => look = new HeroLook(renderer, atlas);
        protected void SetupLook(TextAsset poses, Material material) => look = new HeroLook(visual, poses, material);

        protected virtual void Start()
        {
            if (PortalTransition.TryGetArrival(gameObject.scene.name, out PortalTransition transition))
                transition.Reveal(this);
        }

        protected virtual void LateUpdate()
        {
            look?.Show(action, Time.unscaledTime - actionSince, FaceRight);
        }

        private protected void Pose(HeroAction next, float hold = 0f)
        {
            if (action != next || hold > 0f)
            {
                action = next;
                actionSince = Time.unscaledTime;
            }
            lockUntil = Time.time + hold;
        }

        private protected void AnimateMovement(float speed, float vertical, bool grounded)
        {
            if (Time.time < lockUntil)
                return;
            Pose(grounded ? (speed > .1f ? HeroAction.Run : HeroAction.Idle) : (vertical > 0f ? HeroAction.Jump : HeroAction.Fall));
        }

        public bool TryDamage(Vector3 source)
        {
            if (!UsesSharedDamage || IsTransitioning || IsRecovering || Time.time < immuneUntil)
                return false;
            hearts--;
            immuneUntil = Time.time + 1.15f;
            Vector3 direction = transform.position - source;
            direction.y = 0f;
            if (direction.sqrMagnitude < .01f) direction = Vector3.left;
            Feedback.Play(GameCue.Hurt, transform.position + Vector3.up);
            if (hearts <= 0)
                Recover();
            else
            {
                Pose(HeroAction.Hurt, .34f);
                ApplyHit(direction.normalized);
            }
            return true;
        }

        protected void Recover()
        {
            if (IsRecovering || IsTransitioning)
                return;
            recovery = StartCoroutine(RecoverFromHazard());
        }

        private IEnumerator RecoverFromHazard()
        {
            SetPhysicsActive(false);
            Feedback.Play(GameCue.Respawn, transform.position);
            Pose(HeroAction.Hurt);
            yield return new WaitForSeconds(.23f);
            hearts = MaxHearts;
            transform.position = spawn;
            visual.localScale = visualScale;
            visual.localRotation = initialHeading;
            ResetMotor();
            immuneUntil = Time.time + 1.1f;
            Pose(HeroAction.Respawn, .58f);
            Feedback.Play(GameCue.Arrive, spawn + Vector3.up * .32f);
            SetPhysicsActive(true);
            recovery = null;
        }

        internal IEnumerator EnterPortal(Vector3 doorway)
        {
            IsTransitioning = true;
            SetPhysicsActive(false);
            Vector3 from = transform.position;
            FacePortal(doorway);
            Pose(HeroAction.PortalIn);
            Feedback.Play(GameCue.Portal, doorway + Vector3.up * .9f);
            const float length = .60f;
            for (float time = 0f; time < length; time += Time.unscaledDeltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, time / length);
                transform.position = Vector3.LerpUnclamped(from, doorway, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * .19f);
                visual.localScale = visualScale * Mathf.Lerp(1f, .12f, t * t);
                yield return null;
            }
            transform.position = doorway;
            visual.localScale = visualScale * .12f;
        }

        internal void PrepareArrival()
        {
            IsTransitioning = true;
            SetPhysicsActive(false);
            transform.position = arrivalOrigin != null ? arrivalOrigin.position : spawn;
            visual.localScale = visualScale * .22f;
            visual.localRotation = initialHeading;
            Vector3 destination = ArrivalDestination();
            FacePortal(destination);
            Pose(HeroAction.PortalOut);
        }

        internal IEnumerator ExitPortal()
        {
            Vector3 from = transform.position;
            Vector3 destination = ArrivalDestination();
            Feedback.Play(GameCue.Arrive, from + Vector3.up * .9f);
            const float length = .60f;
            for (float time = 0f; time < length; time += Time.unscaledDeltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, time / length);
                transform.position = Vector3.LerpUnclamped(from, destination, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * .18f);
                visual.localScale = visualScale * Mathf.SmoothStep(.22f, 1f, t);
                yield return null;
            }

            transform.position = destination;
            spawn = destination;
            FinishArrival();
        }

        internal void RestoreAfterCancelledPortal()
        {
            transform.position = spawn;
            visual.localRotation = initialHeading;
            FinishArrival();
        }

        private Vector3 ArrivalDestination()
        {
            if (RiftCleared && finishArrivalPoint != null) return finishArrivalPoint.position;
            return arrivalPoint != null ? arrivalPoint.position : spawn;
        }

        internal void SetCheckpoint(Vector3 position) => spawn = position;

        private void FinishArrival()
        {
            visual.localScale = visualScale;
            ResetMotor();
            immuneUntil = Time.time + 1f;
            IsTransitioning = false;
            SetPhysicsActive(true);
        }

        protected virtual void OnDestroy()
        {
            look?.Dispose();
            if (Current == this) Current = null;
        }

        protected abstract void FacePortal(Vector3 doorway);
        protected abstract void SetPhysicsActive(bool active);
        protected abstract void ResetMotor();
        protected abstract void ApplyHit(Vector3 direction);
    }
}

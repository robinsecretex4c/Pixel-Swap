using System.Collections;
using UnityEngine;

namespace PixelSwap
{
    public abstract class SwapHero : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField] private Transform arrivalOrigin;
        [SerializeField] private Transform arrivalPoint;

        private Vector3 spawn;
        private Vector3 visualScale;
        private Quaternion initialHeading;

        public bool IsTransitioning { get; private set; }
        protected Transform Visual => visual;
        protected Vector3 Spawn => spawn;

        protected virtual void Awake()
        {
            spawn = transform.position;
            visualScale = visual.localScale;
            initialHeading = visual.localRotation;
        }

        protected virtual void Start()
        {
            if (PortalTransition.TryGetArrival(gameObject.scene.name, out PortalTransition transition))
                transition.Reveal(this);
        }

        internal IEnumerator EnterPortal(Vector3 doorway)
        {
            IsTransitioning = true;
            SetPhysicsActive(false);
            Vector3 from = transform.position;
            FacePortal(doorway);
            const float length = .52f;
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
        }

        internal IEnumerator ExitPortal()
        {
            Vector3 from = transform.position;
            Vector3 destination = arrivalPoint != null ? arrivalPoint.position : spawn;
            const float length = .55f;
            for (float time = 0f; time < length; time += Time.unscaledDeltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, time / length);
                transform.position = Vector3.LerpUnclamped(from, destination, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * .18f);
                visual.localScale = visualScale * Mathf.SmoothStep(.22f, 1f, t);
                yield return null;
            }

            transform.position = destination;
            spawn = destination;
            visual.localScale = visualScale;
            OnArrivalComplete();
            IsTransitioning = false;
            SetPhysicsActive(true);
        }

        internal void RestoreAfterCancelledPortal()
        {
            transform.position = spawn;
            visual.localScale = visualScale;
            visual.localRotation = initialHeading;
            OnArrivalComplete();
            IsTransitioning = false;
            SetPhysicsActive(true);
        }

        protected virtual void OnArrivalComplete() { }
        protected abstract void FacePortal(Vector3 doorway);
        protected abstract void SetPhysicsActive(bool active);
    }
}

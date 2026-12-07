using UnityEngine;

namespace PixelSwap
{
    public sealed class PillarFireballLauncher : MonoBehaviour
    {
        [SerializeField] private Renderer ember;
        [SerializeField] private float delay;
        private float readyAt;
        private float releaseAt;
        private Vector3 aim;
        private bool charging;

        private void Start() => readyAt = Time.time + 1.15f + delay;

        private void Update()
        {
            if (SwapHero.Current is not RiftHero hero || !hero.CanEnterPortal)
            {
                charging = false;
                ember.transform.localScale = Vector3.one * .23f;
                return;
            }

            Vector3 muzzle = transform.position + Vector3.up * .32f;
            if (charging)
            {
                float remaining = releaseAt - Time.time;
                ember.transform.localScale = Vector3.one * Mathf.Lerp(.23f, .52f, 1f - remaining / .65f);
                if (remaining > 0) return;
                charging = false;
                readyAt = Time.time + 3.2f;
                var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ball.name = "Pillar fireball";
                ball.transform.SetPositionAndRotation(muzzle + aim * .32f, Quaternion.identity);
                ball.transform.localScale = Vector3.one * .34f;
                ball.GetComponent<Collider>().enabled = false;
                ball.GetComponent<Renderer>().sharedMaterial = ember.sharedMaterial;
                ball.AddComponent<PillarFireball>().Launch(aim);
                Feedback.Play(GameCue.Fire, muzzle, aim);
                return;
            }

            ember.transform.localScale = Vector3.one * .23f;
            if (Time.time < readyAt) return;
            Vector3 delta = hero.transform.position + Vector3.up * .72f - muzzle;
            if (delta.sqrMagnitude > 13f * 13f || delta.sqrMagnitude < .5f) return;
            if (Physics.Raycast(muzzle, delta.normalized, out RaycastHit hit, delta.magnitude,
                    1, QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(hero.transform)) return;
            aim = delta.normalized;
            releaseAt = Time.time + .65f;
            charging = true;
            Feedback.Play(GameCue.Charge, muzzle);
        }
    }
}

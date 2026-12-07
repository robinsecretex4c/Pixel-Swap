using UnityEngine;

namespace PixelSwap
{
    public sealed class PillarFireball : MonoBehaviour
    {
        private Vector3 velocity;
        private float expires;

        public void Launch(Vector3 direction)
        {
            velocity = direction * 8.6f;
            expires = Time.time + 2.8f;
        }

        private void Update()
        {
            if (Time.time >= expires || SwapHero.Current is not RiftHero hero || !hero.CanEnterPortal)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 from = transform.position;
            Vector3 delta = velocity * Time.deltaTime;
            if (delta.sqrMagnitude == 0) return;
            Vector3 player = hero.transform.position + Vector3.up * .72f;
            float closest = Mathf.Clamp01(Vector3.Dot(player - from, delta) / delta.sqrMagnitude);
            bool blocks = Physics.SphereCast(from, .13f, delta.normalized, out RaycastHit hit, delta.magnitude,
                1, QueryTriggerInteraction.Ignore);
            if (blocks && hit.transform.IsChildOf(hero.transform) ||
                (!blocks || closest * delta.magnitude <= hit.distance) &&
                (from + closest * delta - player).sqrMagnitude <= .5f * .5f)
            {
                hero.TryDamage(from);
                Feedback.Play(GameCue.Impact, player);
                Destroy(gameObject);
                return;
            }

            if (blocks)
            {
                Feedback.Play(GameCue.Impact, hit.point);
                Destroy(gameObject);
                return;
            }

            transform.position += delta;
        }
    }
}

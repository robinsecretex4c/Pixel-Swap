using UnityEngine;

namespace PixelSwap
{
    public sealed class MobProjectile : MonoBehaviour
    {
        private Vector3 advance;
        private bool flatWorld;
        private float expires;
        private float nextStreak;

        internal static void Launch(Vector3 from, Vector3 aim, bool flat, Material material)
        {
            Transform visual = Mob1Enemy.BuildEnergyCube("Mob 1 bolt", material);
            visual.position = from;
            if (flat) visual.position -= Vector3.forward * .04f;
            visual.localScale = Vector3.one * .23f;
            MobProjectile shot = visual.gameObject.AddComponent<MobProjectile>();
            shot.advance = aim * (flat ? 8.6f : 10.1f);
            shot.flatWorld = flat;
            shot.expires = Time.time + 2.4f;
        }

        private void Update()
        {
            SwapHero hero = SwapHero.Current;
            if (Time.time >= expires || hero == null || hero.IsTransitioning || hero.Hearts <= 0)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 before = transform.position;
            Vector3 move = advance * Time.deltaTime;
            if (move.sqrMagnitude <= 0f) return;
            Vector3 after = before + move;
            Vector3 target = hero.transform.position + Vector3.up * .76f;
            if (flatWorld) target.z = before.z;
            float closest = Mathf.Clamp01(Vector3.Dot(target - before, move) / move.sqrMagnitude);
            bool hitsHero = (before + closest * move - target).sqrMagnitude <= .54f * .54f;
            float obstruction = float.PositiveInfinity;
            if (flatWorld)
            {
                RaycastHit2D flatHit = Physics2D.Raycast(before, move.normalized, move.magnitude, 1);
                if (flatHit.collider != null) obstruction = flatHit.distance;
            }
            else if (Physics.Raycast(before, move.normalized, out RaycastHit hit, move.magnitude, 1, QueryTriggerInteraction.Ignore) &&
                     hit.transform != hero.transform)
            {
                obstruction = hit.distance;
            }

            hitsHero = hitsHero && closest * move.magnitude <= obstruction;
            bool hitsWall = obstruction < float.PositiveInfinity;
            if (hitsHero || hitsWall)
            {
                if (hitsHero) hero.TryDamage(before);
                Feedback.Play(GameCue.Impact, hitsHero ? target : after, -advance.normalized * .6f);
                Destroy(gameObject);
                return;
            }

            transform.position = after;
            transform.Rotate(180f * Time.deltaTime, 320f * Time.deltaTime, 180f * Time.deltaTime);
            if (Time.time >= nextStreak)
            {
                nextStreak = Time.time + .045f;
                Feedback.BoltTrail(before);
            }
        }
    }
}

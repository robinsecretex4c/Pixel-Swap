using UnityEngine;

namespace PixelSwap
{
    public sealed class RiftBomber : MonoBehaviour
    {
        private enum State { Patrol, Spotted, Sprint, Fall, Gone }

        [SerializeField] private TextAsset poses;
        [SerializeField] private Material palette;
        [SerializeField] private Vector3 patrolOffset = new Vector3(2f, 0f, 0f);
        [SerializeField] private float lavaHeight = -2.34f;

        private HeroLook look;
        private Transform visual;
        private Vector3 home;
        private Vector3 heading;
        private State state;
        private bool returning;
        private float clock;
        private float vertical;
        private float cooldown;
        private float nextTrail;
        private float respawn;
        private bool touchedHero;
        private const float PatrolSpeed = 1.8f;
        private const float SprintSpeed = 7.7f;

        private void Awake()
        {
            home = transform.position;
            visual = new GameObject("Bomber armature").transform;
            visual.SetParent(transform, false);
            look = new HeroLook(visual, poses, palette);
            ResetBomber();
        }

        private void Update()
        {
            clock += Time.deltaTime;
            RiftHero hero = SwapHero.Current as RiftHero;
            if (state == State.Gone)
            {
                if (hero != null && hero.CanEnterPortal && Time.time >= respawn &&
                    (hero.transform.position - home).sqrMagnitude > 12f * 12f)
                    ResetBomber();
                return;
            }

            switch (state)
            {
                case State.Patrol:
                    Patrol(hero);
                    break;
                case State.Spotted:
                    if (clock >= .38f)
                    {
                        Enter(State.Sprint);
                        Feedback.Play(GameCue.BomberRush, transform.position + Vector3.up * .65f, -heading);
                    }
                    break;
                case State.Sprint:
                    Sprint(hero);
                    break;
                case State.Fall:
                    Fall();
                    break;
            }

            if (state == State.Gone) return;
            visual.rotation = Quaternion.RotateTowards(visual.rotation, Quaternion.LookRotation(heading), 840f * Time.deltaTime);
            look.Show((int)state, clock * (state == State.Sprint ? 1.9f : 1f), false,
                state == State.Patrol || state == State.Sprint);
        }

        private void Patrol(RiftHero hero)
        {
            Vector3 target = returning ? home : home + patrolOffset;
            Vector3 remaining = Flat(target - transform.position);
            if (remaining.sqrMagnitude <= .05f)
            {
                returning = !returning;
                return;
            }

            heading = remaining.normalized;
            if (Time.time >= cooldown && CanSee(hero))
            {
                heading = Flat(hero.transform.position - transform.position).normalized;
                touchedHero = false;
                Feedback.Play(GameCue.BomberSpot, transform.position + Vector3.up);
                Enter(State.Spotted);
                return;
            }

            Vector3 next = transform.position + heading * Mathf.Min(remaining.magnitude, PatrolSpeed * Time.deltaTime);
            if (OnGround(next, out float height))
                transform.position = new Vector3(next.x, height, next.z);
            else
                returning = !returning;
        }

        private bool CanSee(RiftHero hero)
        {
            if (hero == null || !hero.CanEnterPortal) return false;
            Vector3 from = transform.position + Vector3.up * 1.08f;
            Vector3 to = hero.transform.position + Vector3.up * .76f - from;
            float distance = to.magnitude;
            if (distance < .1f || distance > 7.8f || Mathf.Abs(to.y) > 2.1f ||
                Vector3.Dot(heading, Flat(to).normalized) < .68f)
                return false;

            return !Physics.Raycast(from, to / distance, out RaycastHit hit, distance, 1, QueryTriggerInteraction.Ignore) ||
                hit.transform == hero.transform;
        }

        private void Sprint(RiftHero hero)
        {
            Vector3 here = transform.position;
            float distance = SprintSpeed * Time.deltaTime;
            if (Physics.Raycast(here + Vector3.up * .62f, heading, out RaycastHit wall,
                distance + .35f, 1, QueryTriggerInteraction.Ignore) && (hero == null || wall.transform != hero.transform))
            {
                cooldown = Time.time + 1.1f;
                returning = true;
                Enter(State.Patrol);
                return;
            }

            Vector3 next = here + heading * distance;
            if (!OnGround(next, out float height))
            {
                transform.position = next;
                vertical = 0f;
                Enter(State.Fall);
                return;
            }
            transform.position = new Vector3(next.x, height, next.z);
            Touch(hero);
            if (Time.time >= nextTrail)
            {
                nextTrail = Time.time + .06f;
                Feedback.BomberTrail(here + Vector3.up * .24f, -heading);
            }
            if (clock >= 1.8f)
            {
                cooldown = Time.time + 1.2f;
                returning = true;
                Enter(State.Patrol);
            }
        }

        private void Touch(RiftHero hero)
        {
            if (hero == null || touchedHero) return;
            Vector3 delta = hero.transform.position - transform.position;
            if (Mathf.Abs(delta.y) > .84f || Flat(delta).sqrMagnitude > .99f * .99f)
                return;
            touchedHero = true;
            hero.TryDamage(transform.position - heading * .3f);
        }

        private void Fall()
        {
            vertical -= 21f * Time.deltaTime;
            Vector3 next = transform.position + (heading * 3.7f + Vector3.up * vertical) * Time.deltaTime;
            // Keep the forward momentum but stop if a lower ledge catches the fall.
            if (Physics.Raycast(next + Vector3.up * (-vertical * Time.deltaTime + .12f), Vector3.down,
                    out RaycastHit hit, -vertical * Time.deltaTime + .15f, 1, QueryTriggerInteraction.Ignore)
                && hit.point.y > lavaHeight && hit.normal.y > .45f)
            {
                transform.position = new Vector3(next.x, hit.point.y, next.z);
                vertical = 0f;
                Enter(State.Sprint);
                return;
            }
            transform.position = next;
            if (next.y > lavaHeight) return;

            Feedback.Play(GameCue.BomberLava, new Vector3(next.x, lavaHeight + .12f, next.z));
            visual.gameObject.SetActive(false);
            respawn = Time.time + 6f;
            Enter(State.Gone);
        }

        private static bool OnGround(Vector3 position, out float height)
        {
            bool found = Physics.Raycast(position + Vector3.up * .44f, Vector3.down, out RaycastHit hit,
                .83f, 1, QueryTriggerInteraction.Ignore) && hit.normal.y > .5f;
            height = found ? hit.point.y : position.y;
            return found;
        }

        private void ResetBomber()
        {
            transform.position = home;
            heading = Flat(patrolOffset).sqrMagnitude > .01f ? Flat(patrolOffset).normalized : transform.forward;
            visual.rotation = Quaternion.LookRotation(heading);
            visual.gameObject.SetActive(true);
            returning = false;
            vertical = 0f;
            Enter(State.Patrol);
            look.Show(0, 0f, false, true);
        }

        private void Enter(State next)
        {
            state = next;
            clock = 0f;
        }

        private static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);
        private void OnDestroy() => look?.Dispose();
    }
}

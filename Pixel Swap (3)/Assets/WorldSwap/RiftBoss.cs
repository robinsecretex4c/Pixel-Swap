using UnityEngine;

namespace PixelSwap
{
    public sealed class RiftBoss : MonoBehaviour
    {
        private enum State { Idle, Warning, Strike, Exposed, Hit, Collapse, Defeated }
        private enum Clip { Idle, SlamWindup, Slam, VolleyWindup, Volley, Exposed, Hit, Collapse }
        private const float WaveSpeed = 11.6f;
        private const float WaveRange = 7.7f;
        private const float FanAngle = 18f;
        private const int MaxHealth = 3;
        private const float BodyRadius = 1.40f;
        private const float FlashDuration = .23f;
        private static readonly Vector3 DashChest = Vector3.up * .74f;
        private static readonly int DamageFlash = Shader.PropertyToID("_DamageFlash");

        [SerializeField] private TextAsset poses;
        [SerializeField] private Material palette;
        [SerializeField] private Material danger;
        [SerializeField] private Material exposed;
        [SerializeField] private Transform portalSeal;

        private HeroLook look;
        private Transform visual;
        private Transform ring;
        private Transform core;
        private Transform aimLines;
        private readonly Transform[] lanes = new Transform[7];
        private readonly Transform[] coreFragments = new Transform[MaxHealth];
        private readonly MeshRenderer[] armorPlates = new MeshRenderer[MaxHealth];
        private MeshRenderer[] rigRenderers;
        private MaterialPropertyBlock flash;
        private State state;
        private float clock;
        private float flashRemaining;
        private int health = MaxHealth;
        private int attacks;
        private bool volley;
        private bool attackFired;
        private bool waveChecked;
        private bool resetPending;
        private float previousRadius;

        internal bool IsDefeated => state == State.Defeated;

        private void Awake()
        {
            visual = new GameObject("Boss armature").transform;
            visual.SetParent(transform, false);
            look = new HeroLook(visual, poses, palette);
            look.Show((int)Clip.Idle, 0f, false, true);
            rigRenderers = visual.GetComponentsInChildren<MeshRenderer>();
            flash = new MaterialPropertyBlock();

            ring = new GameObject("Shockwave tiles").transform;
            ring.SetParent(transform, false);
            ring.localPosition = Vector3.up * .045f;
            for (int i = 0; i < 32; i++)
            {
                float angle = i * (360f / 32);
                Quaternion rotation = Quaternion.Euler(0f, angle, 0f);
                Transform tile = Cube("Shockwave tile", danger, ring);
                tile.localPosition = rotation * Vector3.forward;
                tile.localRotation = rotation;
                tile.localScale = new Vector3(.162f, .09f, .062f);
            }

            aimLines = new GameObject("Volley aim lines").transform;
            aimLines.SetParent(visual, false);
            aimLines.localPosition = Vector3.up * .036f;
            for (int i = 0; i < lanes.Length; i++)
            {
                Transform lane = new GameObject("Volley lane").transform;
                lane.SetParent(aimLines, false);
                lane.localRotation = Quaternion.Euler(0f, (i - 3) * FanAngle, 0f);
                lanes[i] = lane;
                for (int j = 0; j < 5; j++)
                {
                    Transform dash = Cube("Targeting pixel", danger, lane);
                    dash.localPosition = Vector3.forward * (2f + j * 1.17f);
                    dash.localScale = new Vector3(.052f + j * .016f, .022f, .46f);
                }
            }

            core = Cube("Exposed core", exposed, visual);
            for (int i = 0; i < MaxHealth; i++)
            {
                coreFragments[i] = Cube("Core fragment", exposed, visual);
                Transform plate = Cube("Shield plate", exposed, visual);
                armorPlates[i] = plate.GetComponent<MeshRenderer>();
            }
            UpdateShield();
            HideTelegraphs();
        }

        private void LateUpdate()
        {
            if (IsDefeated) return;

            clock += Time.deltaTime;
            if (flashRemaining > 0f)
            {
                flashRemaining = Mathf.Max(0f, flashRemaining - Time.deltaTime);
                SetFlash(flashRemaining / FlashDuration);
            }

            RiftHero hero = SwapHero.Current as RiftHero;
            if (state == State.Collapse)
            {
                Pose(Clip.Collapse, 1.4f);
                if (clock >= 1.5f)
                {
                    visual.gameObject.SetActive(false);
                    if (portalSeal != null) portalSeal.gameObject.SetActive(false);
                    Feedback.Play(GameCue.BossClear, transform.position + Vector3.up);
                    Enter(State.Defeated);
                }
                return;
            }

            if (hero == null || !hero.CanEnterPortal)
            {
                if (state != State.Idle) resetPending = true;
                return;
            }

            Vector3 fromBoss = hero.transform.position - transform.position;
            Vector3 flat = Flat(fromBoss);
            if (resetPending || flat.sqrMagnitude > 17f * 17f || fromBoss.y < -2.5f)
            {
                if (state != State.Idle || resetPending) ResetEncounter();
                return;
            }

            if (TryTakeDash(hero)) return;

            switch (state)
            {
                case State.Idle:
                    Pose(Clip.Idle, 1f, true);
                    Face(flat);
                    if (flat.sqrMagnitude <= 9.5f * 9.5f && fromBoss.y > -1.05f && fromBoss.y < 3.8f)
                        BeginAttack();
                    break;
                case State.Warning:
                    Warn(flat);
                    break;
                case State.Strike:
                    Strike(hero, fromBoss);
                    break;
                case State.Exposed:
                    Recover();
                    break;
                case State.Hit:
                    Pose(Clip.Hit, .55f);
                    if (clock >= .58f) BeginAttack();
                    break;
            }
        }

        private void BeginAttack()
        {
            volley = attacks++ % 2 == 1;
            attackFired = false;
            waveChecked = false;
            previousRadius = 0f;
            Enter(State.Warning);
            Feedback.Play(GameCue.BossWarn, transform.position + Vector3.up * 2f);
        }

        private void Warn(Vector3 direction)
        {
            float duration = health == 1 ? .79f : 1.17f;
            float progress = Mathf.Clamp01(clock / duration);
            if (clock < duration * .67f) Face(direction);
            Pose(volley ? Clip.VolleyWindup : Clip.SlamWindup, duration);
            if (volley)
            {
                for (int i = 0; i < lanes.Length; i++)
                    lanes[i].gameObject.SetActive(health == 1 || (i > 0 && i < lanes.Length - 1));
                aimLines.localScale = new Vector3(1f, .55f + .45f * progress, 1f);
                aimLines.gameObject.SetActive(true);
            }
            else
            {
                ShowRing(WaveRange, .4f + .5f * Mathf.Abs(Mathf.Sin(clock * (16f + 25f * progress))));
            }
            if (clock >= duration) Enter(State.Strike);
        }

        private void Strike(RiftHero hero, Vector3 displacement)
        {
            Pose(volley ? Clip.Volley : Clip.Slam, volley ? .61f : .52f);
            if (clock < .24f) return;
            if (!attackFired)
            {
                attackFired = true;
                Feedback.Play(volley ? GameCue.BossVolley : GameCue.BossSlam,
                    transform.position + Vector3.up * (volley ? 1f : .12f));
                if (volley)
                {
                    Vector3 origin = transform.position + visual.forward * 1.25f + Vector3.up * .78f;
                    int width = health == 1 ? 3 : 2;
                    for (int i = -width; i <= width; i++)
                        MobProjectile.Launch(origin, Quaternion.Euler(0f, i * FanAngle, 0f) * visual.forward, false, danger);
                }
            }

            if (!volley)
            {
                float radius = Mathf.Min(WaveRange, .3f + (clock - .24f) * WaveSpeed);
                float distance = Flat(displacement).magnitude;
                if (!waveChecked && distance >= previousRadius - .48f && distance <= radius + .48f &&
                    displacement.y >= -.4f && displacement.y < .65f)
                {
                    waveChecked = true;
                    hero.TryDamage(transform.position);
                }
                previousRadius = radius;
                ShowRing(radius, 1f);
                if (radius < WaveRange) return;
            }
            else if (clock < .67f)
            {
                return;
            }

            Enter(State.Exposed);
            Feedback.Play(GameCue.BossOpen, CorePosition);
        }

        private Vector3 CorePosition => visual.position + visual.forward * 1.26f + Vector3.up * 1.04f;

        private void Recover()
        {
            Pose(Clip.Exposed, 1f, true);
            Vector3 center = CorePosition;
            core.position = center;
            core.Rotate(82f * Time.deltaTime, 190f * Time.deltaTime, 0f);
            core.localScale = Vector3.one * (.39f + .065f * Mathf.Sin(clock * 10f));
            core.gameObject.SetActive(true);
            for (int i = 0; i < coreFragments.Length; i++)
            {
                float angle = clock * 4f + i * (2f * Mathf.PI / coreFragments.Length);
                Transform plate = coreFragments[i];
                plate.position = center + new Vector3(Mathf.Cos(angle), .5f + Mathf.Sin(angle), Mathf.Sin(angle) * .5f) * .67f;
                plate.localScale = Vector3.one * .16f;
                plate.gameObject.SetActive(i < health);
            }

            if (clock >= (health == 1 ? 2.45f : 2.8f)) BeginAttack();
        }

        private bool TryTakeDash(RiftHero hero)
        {
            if (!hero.TryGetDashSegment(out Vector3 start, out Vector3 end) ||
                !TryGetBodyContact(start + DashChest - transform.position,
                    end + DashChest - transform.position, out float fraction))
                return false;

            Vector3 impact = Vector3.Lerp(start, end, fraction);
            Vector3 outward = Flat(impact - transform.position);
            if (outward.sqrMagnitude < .04f) outward = Flat(start - end);
            outward = outward.normalized;

            health--;
            Vector3 brokenPlate = armorPlates[health].transform.position;
            UpdateShield();
            flashRemaining = FlashDuration;
            SetFlash(1f);
            Feedback.BossArmorBreak(brokenPlate, outward);
            Feedback.Play(GameCue.BossHit, impact + DashChest, outward);
            hero.ReboundFromBoss(impact, outward);
            Enter(health > 0 ? State.Hit : State.Collapse);
            return true;
        }

        internal static bool TryGetBodyContact(Vector3 from, Vector3 to, out float fraction)
        {
            // Find the entering point on the boss's cylinder along the current dash segment.
            fraction = 0f;
            Vector3 start = Flat(from);
            Vector3 step = Flat(to - from);
            float a = step.sqrMagnitude;
            float c = start.sqrMagnitude - BodyRadius * BodyRadius;
            if (a < .000001f) return false;

            if (c > 0f)
            {
                float b = Vector3.Dot(start, step);
                float discriminant = b * b - a * c;
                if (b >= 0f || discriminant < 0f) return false;
                fraction = (-b - Mathf.Sqrt(discriminant)) / a;
                if (fraction < 0f || fraction > 1f) return false;
            }

            float height = Mathf.Lerp(from.y, to.y, fraction);
            return height >= .20f && height <= 4.42f;
        }

        private void UpdateShield()
        {
            for (int i = 0; i < armorPlates.Length; i++)
            {
                MeshRenderer plate = armorPlates[i];
                bool intact = i < health;
                float column = i - 1f;
                plate.transform.localPosition = new Vector3(column * .52f, 2.80f, intact ? 1.14f : .91f);
                plate.transform.localScale = intact ? new Vector3(.43f, .20f, .10f) : new Vector3(.16f, .27f, .075f);
                plate.transform.localRotation = Quaternion.Euler(0f, column * 10f, intact ? 0f : 32f + column * 16f);
                plate.sharedMaterial = intact ? exposed : danger;
            }
        }

        private void SetFlash(float strength)
        {
            flash.SetFloat(DamageFlash, strength);
            foreach (MeshRenderer piece in rigRenderers) piece.SetPropertyBlock(flash);
        }

        private void ShowRing(float radius, float height)
        {
            ring.localScale = new Vector3(radius, height, radius);
            ring.gameObject.SetActive(true);
        }

        private void Face(Vector3 direction)
        {
            if (direction.sqrMagnitude > .025f)
                visual.rotation = Quaternion.RotateTowards(visual.rotation, Quaternion.LookRotation(direction), 175f * Time.deltaTime);
        }

        private static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        private void Pose(Clip clip, float duration, bool repeat = false)
        {
            // HeroLook uses a 12 Hz bake. Map one-shot clips exactly to the state timing.
            float seconds = clip switch
            {
                Clip.SlamWindup => 14f / 12f,
                Clip.Slam => 6f / 12f,
                Clip.VolleyWindup => 1f,
                Clip.Volley => 7f / 12f,
                Clip.Hit => 7f / 12f,
                Clip.Collapse => 17f / 12f,
                _ => 1f
            };
            look.Show((int)clip, clock / duration * seconds, false, repeat);
        }

        private void ResetEncounter()
        {
            resetPending = false;
            health = MaxHealth;
            attacks = 0;
            flashRemaining = 0f;
            SetFlash(0f);
            UpdateShield();
            Enter(State.Idle);
        }

        private void Enter(State next)
        {
            state = next;
            clock = 0f;
            HideTelegraphs();
        }

        private void HideTelegraphs()
        {
            ring.gameObject.SetActive(false);
            aimLines.gameObject.SetActive(false);
            core.gameObject.SetActive(false);
            foreach (Transform plate in coreFragments) plate.gameObject.SetActive(false);
        }

        private static Transform Cube(string label, Material material, Transform parent) =>
            Mob1Enemy.BuildEnergyCube(label, material, parent);

        private void OnDestroy() => look?.Dispose();
    }
}

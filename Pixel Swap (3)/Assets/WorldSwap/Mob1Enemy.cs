using UnityEngine;

namespace PixelSwap
{
    public sealed class Mob1Enemy : MonoBehaviour
    {
        [SerializeField] private bool flatWorld;
        [SerializeField] private bool sentry;
        [SerializeField] private Texture2D animationAtlas;
        [SerializeField] private TextAsset poses;
        [SerializeField] private Material mobMaterial;
        [SerializeField] private Material energyMaterial;
        [SerializeField] private Vector3 patrolOffset = new Vector3(1.3f, 0f, 0f);
        [SerializeField, Min(.1f)] private float speed = 1.65f;

        private SpriteRenderer spriteRenderer;
        private Transform visual;
        private Transform warning;
        private Vector3 origin;
        private float time;
        private float fireAt = float.PositiveInfinity;
        private float readyAt;
        private Vector3 aim;
        private bool movingRight;
        private HeroLook look;
        private float fireAnimationStarted = float.NegativeInfinity;

        private void Awake()
        {
            origin = transform.position;
            GameObject holder = new GameObject("Mob 1 visual");
            visual = holder.transform;
            visual.SetParent(transform, false);
            if (flatWorld)
            {
                spriteRenderer = holder.AddComponent<SpriteRenderer>();
                spriteRenderer.sortingOrder = 8;
                look = new HeroLook(spriteRenderer, animationAtlas, new[] { 8, 6, 6 });
            }
            else
            {
                look = new HeroLook(visual, poses, mobMaterial, sentry);
            }

            warning = BuildEnergyCube("Sentry charge", energyMaterial, transform);
            warning.gameObject.SetActive(false);
            if (sentry && !flatWorld)
            {
                Transform cannon = BuildEnergyCube("Sentry orange barrel", energyMaterial, visual);
                cannon.localPosition = new Vector3(0f, .9f, .50f);
                cannon.localScale = new Vector3(.26f, .19f, .39f);
            }
            readyAt = Time.time + 1.15f;
        }

        private void Update()
        {
            SwapHero hero = SwapHero.Current;
            if (hero == null || hero.IsTransitioning || hero.Hearts <= 0)
            {
                CancelCharge();
                return;
            }

            Vector3 from = transform.position + Vector3.up * .86f;
            Vector3 target = hero.transform.position + Vector3.up * .79f;
            Vector3 toHero = target - from;
            if (flatWorld) toHero.z = 0f;
            if (toHero.sqrMagnitude < .79f * .79f)
                hero.TryDamage(transform.position);

            if (!sentry)
            {
                Patrol();
                return;
            }

            if (fireAt < float.PositiveInfinity)
            {
                if (Time.time >= fireAt)
                {
                    warning.gameObject.SetActive(false);
                    fireAt = float.PositiveInfinity;
                    readyAt = Time.time + 1.8f;
                    fireAnimationStarted = Time.time;
                    Vector3 muzzle = from + aim * .52f;
                    Feedback.Play(GameCue.Fire, muzzle, aim);
                    MobProjectile.Launch(muzzle, aim, flatWorld, energyMaterial);
                    return;
                }
                warning.localPosition = Vector3.up * .86f + aim * .64f;
                warning.localScale = Vector3.one * Mathf.Lerp(.11f, .32f, 1f - (fireAt - Time.time) / .48f);
                warning.Rotate(120f * Time.deltaTime, 240f * Time.deltaTime, 60f * Time.deltaTime);
                return;
            }

            LookAt(toHero);
            if (Time.time < readyAt || toHero.sqrMagnitude > 11f * 11f || toHero.sqrMagnitude < .8f ||
                !CanSeeHero(from, toHero, hero))
                return;
            aim = toHero.normalized;
            fireAt = Time.time + .48f;
            warning.gameObject.SetActive(true);
            Feedback.Play(GameCue.Charge, from);
        }

        private void LateUpdate()
        {
            if (fireAt < float.PositiveInfinity)
                look.Show(1, .48f - (fireAt - Time.time), movingRight, false);
            else if (Time.time - fireAnimationStarted < .46f)
                look.Show(2, Time.time - fireAnimationStarted, movingRight, false);
            else
                look.Show(0, sentry ? 0f : Time.time, movingRight, true);
        }

        private void OnDestroy() => look?.Dispose();

        private bool CanSeeHero(Vector3 from, Vector3 delta, SwapHero hero)
        {
            if (flatWorld) return Physics2D.Raycast(from, delta.normalized, delta.magnitude, 1).collider == null;
            return !Physics.Raycast(from, delta.normalized, out RaycastHit hit, delta.magnitude, 1, QueryTriggerInteraction.Ignore) ||
                hit.transform == hero.transform;
        }

        private void Patrol()
        {
            time += Time.deltaTime * speed / Mathf.Max(.2f, patrolOffset.magnitude);
            float sweep = Mathf.Sin(time);
            transform.position = origin + patrolOffset * sweep;
            Vector3 travel = patrolOffset * Mathf.Cos(time);
            if (travel.sqrMagnitude > .025f) LookAt(travel);
        }

        private void LookAt(Vector3 direction)
        {
            if (flatWorld)
            {
                movingRight = direction.x > 0f;
            }
            else
            {
                direction.y = 0f;
                if (direction.sqrMagnitude > .02f)
                    visual.rotation = Quaternion.RotateTowards(visual.rotation, Quaternion.LookRotation(direction), 720f * Time.deltaTime);
            }
        }

        private void CancelCharge()
        {
            if (fireAt == float.PositiveInfinity) return;
            warning.gameObject.SetActive(false);
            fireAt = float.PositiveInfinity;
            readyAt = Time.time + .65f;
        }

        internal static Transform BuildEnergyCube(string name, Material material, Transform parent = null)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            Collider collider = item.GetComponent<Collider>();
            collider.enabled = false;
            Destroy(collider);
            item.GetComponent<Renderer>().sharedMaterial = material;
            item.transform.SetParent(parent, false);
            return item.transform;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(1000)]
public sealed class ActionSpriteAnimation : MonoBehaviour
{
    private SpriteRenderer image;
    private Deplacement2D hero;
    private PixelSwap.SwapHero transition;
    private Rigidbody2D body;
    private Vector3 scale, poseScale, restPosition;
    private Sprite wall, dash, jump;
    private float dashUntil;
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[16];
    private readonly List<SpriteRenderer> surfaces = new List<SpriteRenderer>();

    private static readonly List<ActionSpriteAnimation> sentries = new List<ActionSpriteAnimation>();
    private Sentinelle sentry;
    private SpriteRenderer sentryImage;
    private Sprite[] flames;
    private float readyAt;
    private bool projectile;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        sentries.Clear();
        SceneManager.sceneLoaded -= SetupScene;
        SceneManager.sceneLoaded += SetupScene;
    }

    private static void SetupScene(Scene scene, LoadSceneMode mode)
    {
        foreach (var actor in FindObjectsByType<Deplacement2D>())
        {
            if (actor.gameObject.scene != scene) continue;
            var animation = actor.gameObject.AddComponent<ActionSpriteAnimation>();
            animation.hero = actor;
            animation.body = actor.rb;
            animation.transition = actor.GetComponent<PixelSwap.SwapHero>();
            animation.image = actor.GetComponentInChildren<SpriteRenderer>();
            animation.InitializeHero();
        }
        foreach (var actor in FindObjectsByType<Sentinelle>())
        {
            if (actor.gameObject.scene != scene || !actor.BDF) continue;
            // Animate the existing child, keeping the placement chosen in the scene.
            var hand = actor.transform.Find("boule de feu 1 rework_0");
            if (!hand || !hand.TryGetComponent(out SpriteRenderer flame)) continue;
            var animation = actor.gameObject.AddComponent<ActionSpriteAnimation>();
            animation.sentry = actor;
            animation.sentryImage = actor.GetComponent<SpriteRenderer>();
            animation.image = flame;
            animation.restPosition = hand.localPosition;
            animation.flames = new[] { Load("boule de feu 1 rework"), Load("BDF 2 REWORK") };
            flame.sortingLayerID = animation.sentryImage.sortingLayerID;
            flame.sortingOrder = animation.sentryImage.sortingOrder + 1;
            sentries.Add(animation);
        }
    }

    private static Sprite Load(string name) => Resources.Load<Sprite>("ActionSprites/" + name);

    private void InitializeHero()
    {
        restPosition = image.transform.localPosition;
        scale = image.transform.localScale;
        Vector3 worldScale = image.transform.lossyScale;
        poseScale = scale;
        if (Mathf.Abs(worldScale.x) > Mathf.Epsilon)
            poseScale.x *= Mathf.Abs(worldScale.y / worldScale.x);
        wall = Load("contre les murs");
        dash = Load("dash");
        jump = Load("jump");
        hero.Dashed += OnDash;
    }

    private void OnDash() => dashUntil = Time.time + hero.dashDuration;

    private void LateUpdate()
    {
        if (hero) ShowHero();
        else if (sentry) ShowHand();
        else if (projectile && image)
        {
            image.sprite = flames[(int)(Time.time * 10) % flames.Length];
            Vector2 velocity = body.linearVelocity;
            if (velocity.sqrMagnitude > .01f)
                image.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg);
        }
    }

    private void ShowHero()
    {
        image.transform.localPosition = restPosition;
        if (transition && transition.IsTransitioning) return;
        bool grounded = false;
        int side = -1;
        int count = body.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            grounded |= contacts[i].normal.y > .5f;
            if (Mathf.Abs(contacts[i].normal.x) > .5f && contacts[i].collider.CompareTag("Ground"))
                side = i;
        }
        Sprite pose = !grounded && side >= 0 ? wall :
            Time.time < dashUntil ? dash :
            !grounded && hero.jumpCount >= 2 ? jump : null;
        if (!pose) { image.transform.localScale = scale; return; }
        image.sprite = pose;
        image.transform.localScale = poseScale;
        if (pose != wall)
        {
            image.flipX = hero.direction < 0;
            return;
        }

        // The unflipped artwork has its back and glove at the right edge.
        var contact = contacts[side];
        bool wallOnLeft = contact.normal.x > 0;
        image.flipX = wallOnLeft;
        float surface = WallEdge(contact, wallOnLeft);
        float glove = wallOnLeft ? image.bounds.min.x : image.bounds.max.x;
        image.transform.position += Vector3.right * (surface - glove);
    }

    private float WallEdge(ContactPoint2D contact, bool left)
    {
        // Several wall tiles share one object. Choose only the edge beside the hero.
        var collider = contact.collider;
        float edge = left ? collider.bounds.max.x : collider.bounds.min.x;
        float result = edge;
        float nearest = .1f;
        collider.GetComponentsInChildren(false, surfaces);
        foreach (var tile in surfaces)
        {
            if (!tile.enabled) continue;
            var bounds = tile.bounds;
            if (bounds.max.y < image.bounds.min.y || bounds.min.y > image.bounds.max.y) continue;
            float candidate = left ? bounds.max.x : bounds.min.x;
            float distance = Mathf.Abs(candidate - edge);
            if (distance >= nearest) continue;
            result = candidate;
            nearest = distance;
        }
        return result;
    }

    private void ShowHand()
    {
        bool right = sentry.Hero && sentry.Hero.position.x > sentry.transform.position.x;
        sentryImage.flipX = right;
        image.flipX = right;
        Vector3 hand = restPosition;
        if (right) hand.x = -hand.x;
        image.transform.localPosition = hand;
        image.enabled = Time.time >= readyAt;
        image.sprite = flames[(int)(Time.time * 8) % flames.Length];
    }

    private void Awake()
    {
        if (TryGetComponent(out Rigidbody2D rb) && !GetComponent<Deplacement2D>() && !GetComponent<Sentinelle>())
            ConfigureProjectile(rb);
    }

    private void ConfigureProjectile(Rigidbody2D rb)
    {
        projectile = true;
        body = rb;
        flames = new[] { Load("bdfL 1"), Load("bdfL 2") };
        // Rotate only the art. The trigger, velocity and damage stay on the original object.
        var original = GetComponent<SpriteRenderer>();
        var visual = new GameObject("Flamme en vol");
        visual.transform.SetParent(transform, false);
        if (TryGetComponent(out CircleCollider2D circle)) visual.transform.localPosition = circle.offset;
        image = visual.AddComponent<SpriteRenderer>();
        image.sharedMaterial = original.sharedMaterial;
        image.sortingLayerID = original.sortingLayerID;
        image.sortingOrder = original.sortingOrder;
        image.sprite = flames[0];
        original.enabled = false;

        // Sentinelle instantiates at its own position. Hide only that sentry's charge.
        foreach (var owner in sentries)
        {
            if (!owner || owner.transform.position != transform.position) continue;
            owner.readyAt = Time.time + owner.sentry.dureePause * .5f;
            owner.image.enabled = false;
            image.sortingOrder = owner.image.sortingOrder;
            break;
        }
    }

    private void OnDestroy()
    {
        if (hero) hero.Dashed -= OnDash;
        sentries.Remove(this);
    }
}

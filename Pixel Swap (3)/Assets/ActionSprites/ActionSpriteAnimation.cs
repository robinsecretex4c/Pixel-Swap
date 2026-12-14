using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(1000)]
public sealed class ActionSpriteAnimation : MonoBehaviour
{
    private SpriteRenderer image;
    private Deplacement2D hero;
    private Sentinelle sentry;
    private Rigidbody2D body;
    private Sprite idle;
    private Sprite wall;
    private Sprite dash;
    private Sprite jump;
    private Sprite[] flames;
    private Vector3 scale;
    private float dashUntil;
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[16];
    private bool projectile;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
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
            animation.image = actor.GetComponentInChildren<SpriteRenderer>();
            animation.InitializeHero();
        }
        foreach (var actor in FindObjectsByType<Sentinelle>())
        {
            if (actor.gameObject.scene != scene || !actor.BDF) continue;
            var animation = actor.gameObject.AddComponent<ActionSpriteAnimation>();
            animation.sentry = actor;
            animation.flames = new[] { Load("boule de feu 1 rework"), Load("BDF 2 REWORK") };
            var flame = new GameObject("Flamme en main - animation");
            flame.transform.SetParent(actor.transform, false);
            animation.image = flame.AddComponent<SpriteRenderer>();
            var actorImage = actor.GetComponent<SpriteRenderer>();
            animation.image.sortingOrder = actorImage ? actorImage.sortingOrder + 1 : 10;
            flame.transform.localPosition = new Vector3(-.6f, .9f, -.01f);
            flame.transform.localScale = Vector3.one * .55f;
        }
    }

    private static Sprite Load(string name) => Resources.Load<Sprite>("ActionSprites/" + name);

    private void InitializeHero()
    {
        idle = image.sprite;
        scale = image.transform.localScale;
        wall = Load("contre les murs");
        dash = Load("dash");
        jump = Load("jump");
        hero.Dashed += OnDash;
    }

    private void Awake()
    {
        if (GetComponent<Rigidbody2D>() && !GetComponent<Deplacement2D>()) ConfigureProjectile();
    }

    private void OnDash() => dashUntil = Time.time + hero.dashDuration;

    private void LateUpdate()
    {
        if (hero)
        {
            var transition = GetComponent<PixelSwap.SwapHero>();
            if (transition && transition.IsTransitioning) return;
            bool grounded = false;
            float wallNormal = 0;
            int count = body.GetContacts(contacts);
            for (int i = 0; i < count; i++)
            {
                grounded |= contacts[i].normal.y > .5f;
                if (Mathf.Abs(contacts[i].normal.x) > .5f) wallNormal = contacts[i].normal.x;
            }
            Sprite pose = Time.time < dashUntil ? dash :
                !grounded && wallNormal != 0 ? wall :
                !grounded && hero.jumpCount >= 2 ? jump : null;
            if (!pose) { image.transform.localScale = scale; return; }
            image.sprite = pose;
            image.flipX = pose == wall ? wallNormal < 0 : hero.direction < 0;
            image.transform.localScale = new Vector3(
                scale.x * idle.bounds.size.x / pose.bounds.size.x,
                scale.y * idle.bounds.size.y / pose.bounds.size.y, scale.z);
        }
        else if (sentry)
        {
            image.sprite = flames[(int)(Time.time * 8) % flames.Length];
            if (sentry.Hero)
            {
                bool right = sentry.Hero.position.x > sentry.transform.position.x;
                var position = image.transform.localPosition;
                position.x = right ? .6f : -.6f;
                image.transform.localPosition = position;
            }
        }
        else if (projectile && image)
        {
            image.sprite = flames[(int)(Time.time * 10) % flames.Length];
            Vector2 velocity = body.linearVelocity;
            if (velocity.sqrMagnitude > .01f)
                image.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg);
        }
    }

    public void ConfigureProjectile()
    {
        projectile = true;
        body = GetComponent<Rigidbody2D>();
        image = GetComponent<SpriteRenderer>();
        flames = new[] { Load("bdfL 1"), Load("bdfL 2") };
    }

    private void OnDestroy()
    {
        if (hero) hero.Dashed -= OnDash;
    }
}

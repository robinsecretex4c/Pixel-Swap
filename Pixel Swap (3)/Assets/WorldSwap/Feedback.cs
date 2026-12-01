using UnityEngine;

namespace PixelSwap
{
    internal enum GameCue
    {
        Step, Jump, DoubleJump, Dash, Land, Hurt, Portal, Arrive, Respawn, Charge, Fire, Impact, Clear,
        BossWarn, BossSlam, BossVolley, BossOpen, BossHit, BossClear, BomberSpot, BomberRush, BomberLava
    }

    public sealed class Feedback : MonoBehaviour
    {
        [SerializeField] private bool flatWorld;
        [SerializeField] private Material particleMaterial;
        private static Feedback current;
        private readonly AudioClip[] clips = new AudioClip[(int)GameCue.BomberLava + 1];
        private AudioSource sound;
        private AudioSource ambience;
        private ParticleSystem sparks;
        private Texture2D fullHeart;
        private Texture2D emptyHeart;
        private float shake;
        private int lastHearts = 3;
        private float damageTime = -2f;

        public static Vector3 ShakeOffset
        {
            get
            {
                if (current == null || current.shake <= 0f) return Vector3.zero;
                float time = Time.unscaledTime;
                return new Vector3(Mathf.Sin(time * 143f), Mathf.Cos(time * 107f), 0f) * current.shake;
            }
        }

        private void Awake()
        {
            current = this;
            sound = gameObject.AddComponent<AudioSource>();
            sound.playOnAwake = false;
            ambience = gameObject.AddComponent<AudioSource>();
            ambience.playOnAwake = false;
            ambience.loop = true;
            ambience.volume = flatWorld ? .16f : .19f;
            for (int i = 0; i < clips.Length; i++)
                clips[i] = MakeClip((GameCue)i);
            ambience.clip = MakeAmbience(flatWorld);
            ambience.Play();

            GameObject emitter = new GameObject("Square particles");
            emitter.transform.SetParent(transform, false);
            sparks = emitter.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = sparks.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 380;
            main.playOnAwake = false;
            ParticleSystem.EmissionModule emission = sparks.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = sparks.shape;
            shape.enabled = false;
            ParticleSystemRenderer renderer = emitter.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = particleMaterial;
            renderer.sortingOrder = 20;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            sparks.Play();

            fullHeart = Heart(new Color32(255, 88, 130, 255), new Color32(255, 174, 193, 255));
            emptyHeart = Heart(new Color32(60, 53, 78, 255), new Color32(100, 83, 106, 255));
        }

        private void Update()
        {
            shake = Mathf.MoveTowards(shake, 0f, .37f * Time.unscaledDeltaTime);
            if (SwapHero.Current != null && SwapHero.Current.Hearts != lastHearts)
            {
                if (SwapHero.Current.Hearts < lastHearts) damageTime = Time.unscaledTime;
                lastHearts = SwapHero.Current.Hearts;
            }
        }

        internal static void Play(GameCue cue, Vector3 position, Vector3 direction = default)
        {
            if (current == null) return;
            current.Emit(cue, position, direction);
        }

        internal static void Trail(Vector3 position)
        {
            if (current != null)
                current.Burst(position, 3, .36f, .27f, .21f, new Color(.40f, 1f, .83f, .75f), Vector3.zero);
        }

        internal static void BoltTrail(Vector3 position)
        {
            if (current != null)
                current.Burst(position, 2, .4f, .21f, .12f, new Color(1f, .51f, .13f, .72f), Vector3.zero);
        }

        internal static void BomberTrail(Vector3 position, Vector3 direction)
        {
            if (current != null)
                current.Burst(position, 4, 1.65f, .29f, .12f, new Color(.83f, .34f, .83f, .85f), direction);
        }

        internal static void BossArmorBreak(Vector3 position, Vector3 outward)
        {
            if (current == null) return;
            current.Burst(position, 26, 4.1f, .74f, .23f, new Color(.40f, 1f, .86f), outward * 3f + Vector3.up * 1.9f);
            current.Burst(position, 31, 5.5f, .59f, .17f, new Color(1f, .20f, .08f), outward * 2f + Vector3.up * 2.4f);
        }

        private void Emit(GameCue cue, Vector3 position, Vector3 direction)
        {
            float volume = cue == GameCue.Step ? .24f : cue == GameCue.Charge || cue == GameCue.Impact ? .54f : .74f;
            if ((cue == GameCue.Charge || cue == GameCue.Fire || cue == GameCue.Impact) && SwapHero.Current != null)
                volume *= Mathf.Clamp01(1.05f - Vector3.Distance(position, SwapHero.Current.transform.position) / 21f);
            if (cue >= GameCue.BossWarn && SwapHero.Current != null)
                volume *= Mathf.Clamp01(1.15f - Vector3.Distance(position, SwapHero.Current.transform.position) / 25f);
            sound.PlayOneShot(clips[(int)cue], volume);
            switch (cue)
            {
                case GameCue.Step:
                    Burst(position, 3, .8f, .18f, .11f, new Color(.78f, .76f, .95f), Vector3.up);
                    break;
                case GameCue.Jump:
                    Burst(position, 14, 2.4f, .39f, .13f, new Color(1f, .84f, .44f), Vector3.down);
                    break;
                case GameCue.DoubleJump:
                    Burst(position, 27, 4.1f, .47f, .15f, new Color(.55f, 1f, .79f), Vector3.zero);
                    break;
                case GameCue.Dash:
                    Burst(position, 29, 4.7f, .39f, .12f, new Color(.49f, .96f, 1f), -direction * 3f);
                    shake = .036f;
                    break;
                case GameCue.Land:
                    Burst(position, 15, 2.3f, .36f, .12f, flatWorld ? new Color(.89f, .82f, 1f) : new Color(1f, .54f, .29f), Vector3.up * .32f);
                    shake = .033f;
                    break;
                case GameCue.Hurt:
                    Burst(position, 24, 4f, .42f, .16f, new Color(1f, .25f, .38f), Vector3.up);
                    shake = .098f;
                    break;
                case GameCue.Portal:
                case GameCue.Arrive:
                    Burst(position, 53, 4.3f, .70f, .13f, new Color(.90f, .47f, 1f), Vector3.up * .51f);
                    break;
                case GameCue.Clear:
                    Burst(position, 82, 5.2f, 1.2f, .20f, new Color(.90f, 1f, .48f), Vector3.up * 1.6f);
                    break;
                case GameCue.Respawn:
                    Burst(position, 27, 3.8f, .39f, .19f, new Color(1f, .40f, .58f), Vector3.up);
                    break;
                case GameCue.Charge:
                    Burst(position, 12, 1.3f, .43f, .13f, new Color(1f, .75f, .32f), Vector3.zero);
                    break;
                case GameCue.BossWarn:
                    Burst(position, 30, 2.45f, .69f, .16f, new Color(1f, .33f, .10f), Vector3.up);
                    break;
                case GameCue.BossSlam:
                    Burst(position, 74, 6.5f, .51f, .24f, new Color(1f, .26f, .045f), Vector3.up * 1.7f);
                    Burst(position, 31, 3.3f, .75f, .29f, new Color(.45f, .18f, .15f), Vector3.up * .8f);
                    shake = .085f * volume;
                    break;
                case GameCue.BossVolley:
                    Burst(position, 39, 3.8f, .42f, .15f, new Color(1f, .56f, .12f), Vector3.up);
                    break;
                case GameCue.BossOpen:
                    Burst(position, 21, 1.35f, .65f, .14f, new Color(.21f, 1f, .81f), Vector3.up * .6f);
                    break;
                case GameCue.BossHit:
                    Burst(position, 47, 5.2f, .56f, .22f, new Color(1f, .41f, .16f), direction * 2.8f + Vector3.up * 2f);
                    shake = .106f * volume;
                    break;
                case GameCue.BossClear:
                    Burst(position, 95, 6.35f, 1.10f, .28f, new Color(1f, .53f, .11f), Vector3.up * 3f);
                    Burst(position, 61, 3.15f, 1.45f, .14f, new Color(.22f, 1f, .82f), Vector3.up * 4.2f);
                    shake = .10f * volume;
                    break;
                case GameCue.BomberSpot:
                    Burst(position, 14, 1.3f, .40f, .12f, new Color(1f, .37f, .77f), Vector3.up * 2.45f);
                    break;
                case GameCue.BomberRush:
                    Burst(position, 26, 3.7f, .39f, .18f, new Color(.84f, .38f, 1f), direction * 2f);
                    break;
                case GameCue.BomberLava:
                    Burst(position, 58, 4.1f, .57f, .21f, new Color(1f, .32f, .07f), Vector3.up * 3.1f);
                    Burst(position, 24, 1.8f, .92f, .22f, new Color(.56f, .40f, .53f), Vector3.up * 2.4f);
                    shake = .062f * volume;
                    break;
                case GameCue.Fire:
                case GameCue.Impact:
                    Burst(position, 15, 3f, .30f, .14f, new Color(1f, .57f, .20f), direction);
                    break;
            }
        }

        private void Burst(Vector3 at, int count, float speed, float time, float size, Color color, Vector3 bias)
        {
            if (flatWorld) at.z = -.45f;
            for (int i = 0; i < count; i++)
            {
                Vector3 spread = Random.insideUnitSphere;
                if (flatWorld) spread.z = 0f;
                Color shade = Color.Lerp(color, new Color(1f, .98f, .88f, color.a), Random.Range(0f, .53f));
                sparks.Emit(new ParticleSystem.EmitParams
                {
                    position = at,
                    velocity = spread * speed + bias,
                    startColor = shade,
                    startLifetime = time * Random.Range(.62f, 1.18f),
                    startSize = size * Random.Range(.65f, 1.36f),
                    rotation = Random.value > .6f ? 45f : 0f
                }, 1);
            }
        }

        private static AudioClip MakeClip(GameCue cue)
        {
            float[] duration = { .09f, .22f, .30f, .24f, .17f, .32f, .68f, .48f, .34f, .49f, .21f, .16f, .92f };
            float[] start = { 105, 235, 305, 650, 132, 320, 175, 320, 355, 210, 505, 133, 260 };
            float[] end = { 66, 590, 965, 155, 47, 105, 740, 670, 65, 690, 130, 54, 780 };
            float[] noise = { .36f, .11f, .07f, .47f, .33f, .22f, .12f, .11f, .32f, .04f, .28f, .42f, .04f };
            const int sampleRate = 24000;
            int id = (int)cue;
            (float seconds, float low, float high, float grit) = cue switch
            {
                GameCue.BossWarn => (.98f, 81f, 410f, .06f),
                GameCue.BossSlam => (.82f, 102f, 37f, .49f),
                GameCue.BossVolley => (.36f, 510f, 133f, .28f),
                GameCue.BossOpen => (.50f, 480f, 829f, .025f),
                GameCue.BossHit => (.60f, 395f, 91f, .35f),
                GameCue.BossClear => (1.43f, 175f, 690f, .11f),
                GameCue.BomberSpot => (.34f, 490f, 990f, .06f),
                GameCue.BomberRush => (.41f, 582f, 105f, .30f),
                GameCue.BomberLava => (.76f, 194f, 49f, .68f),
                _ => (duration[id], start[id], end[id], noise[id])
            };
            int length = Mathf.CeilToInt(sampleRate * seconds);
            float[] samples = new float[length];
            System.Random random = new System.Random(900 + id);
            float phase = 0f;
            float smoothNoise = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = (float)i / length;
                float dt = (float)i / sampleRate;
                float glide = Mathf.SmoothStep(low, high, t);
                phase += Mathf.PI * 2f * glide / sampleRate;
                smoothNoise = Mathf.Lerp(smoothNoise, (float)random.NextDouble() * 2f - 1f, .34f);
                float harmonic = Mathf.Sin(phase) * .55f + Mathf.Sin(phase * 2f) * .15f +
                    Mathf.Sin(phase * 3.01f) * .11f;
                float attack = Mathf.Clamp01(dt / .008f);
                float tail = Mathf.Pow(1f - t, cue == GameCue.Portal || cue == GameCue.Charge ? 1f : 2.1f);
                float tone = harmonic * (.86f - grit) + smoothNoise * grit;
                if (cue == GameCue.BossWarn || cue == GameCue.BomberSpot)
                    tone *= .65f + .35f * Mathf.Cos(t * Mathf.PI * (cue == GameCue.BossWarn ? 11f : 5f));
                if (cue == GameCue.BossSlam || cue == GameCue.BomberLava)
                    tone += Mathf.Sin(dt * Mathf.PI * 94f) * .44f * (1f - t);
                if (cue == GameCue.BossOpen || cue == GameCue.BossClear)
                    tone += Mathf.Sin(phase * 2.001f) * .19f * Mathf.Sin(t * Mathf.PI);
                if (cue == GameCue.DoubleJump || cue == GameCue.Portal || cue == GameCue.Arrive || cue == GameCue.Clear)
                    tone += Mathf.Sin(phase * 1.498f) * .25f * Mathf.Sin(t * Mathf.PI);
                float bass = cue == GameCue.Land || cue == GameCue.Hurt || cue == GameCue.Impact || cue == GameCue.Dash
                    ? Mathf.Sin(dt * Mathf.PI * 104f) * .27f * (1f - t) : 0f;
                samples[i] = (tone + bass) * attack * tail * .73f;
                int echo = (int)(sampleRate * .046f);
                if (i >= echo && seconds >= .24f && i < length - 1)
                    samples[i] += samples[i - echo] * .18f * (1f - t);
            }
            AudioClip clip = AudioClip.Create(cue.ToString(), length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip MakeAmbience(bool meadow)
        {
            const int rate = 12000;
            const int seconds = 6;
            float[] data = new float[rate * seconds];
            System.Random random = new System.Random(431);
            float breeze = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float t = (float)i / data.Length;
                float mix = Mathf.Sin(t * Mathf.PI);
                breeze = Mathf.Lerp(breeze, (float)random.NextDouble() * 2f - 1f, meadow ? .024f : .047f);
                float home = meadow ? 156f : 46f;
                float a = Mathf.Sin(t * seconds * home * Mathf.PI * 2f);
                float b = Mathf.Sin(t * seconds * (home * 1.5f) * Mathf.PI * 2f);
                float p = Mathf.Sin(t * Mathf.PI * 12f);
                data[i] = (breeze * .95f * mix + (a + b * .37f) * (.044f + p * .021f)) * .64f;
            }
            AudioClip clip = AudioClip.Create(meadow ? "Meadow wind" : "Rift rumble", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static Texture2D Heart(Color baseColor, Color highlight)
        {
            string[] rows = { ".##.##.", "#######", "#######", ".#####.", "..###..", "...#..." };
            Texture2D icon = new Texture2D(7, 6, TextureFormat.RGBA32, false);
            icon.filterMode = FilterMode.Point;
            for (int y = 0; y < 6; y++)
                for (int x = 0; x < 7; x++)
                    icon.SetPixel(x, 5 - y, rows[y][x] == '.' ? Color.clear : y < 2 && x is 1 or 2 ? highlight : baseColor);
            icon.Apply();
            return icon;
        }

        private void OnGUI()
        {
            if (SwapHero.Current == null || Event.current.type != EventType.Repaint) return;
            int unit = Mathf.Max(3, Screen.height / 152);
            Color saved = GUI.color;
            GUI.depth = -100;
            GUI.color = new Color(.075f, .05f, .15f, .94f);
            GUI.DrawTexture(new Rect(unit * 3, unit * 3, unit * 31, unit * 10), Texture2D.whiteTexture);
            bool blink = Time.unscaledTime - damageTime < .24f;
            for (int index = 0; index < SwapHero.MaxHearts; index++)
            {
                bool full = index < SwapHero.Current.Hearts;
                GUI.color = !full && blink && index == SwapHero.Current.Hearts ? new Color(1f, .6f, .7f) : Color.white;
                GUI.DrawTexture(new Rect(unit * (5 + index * 9), unit * 5, unit * 7, unit * 6), full ? fullHeart : emptyHeart);
            }
            GUI.color = saved;
        }

        private void OnDestroy()
        {
            if (current == this) current = null;
            foreach (AudioClip clip in clips) Destroy(clip);
            if (ambience != null) Destroy(ambience.clip);
            Destroy(fullHeart);
            Destroy(emptyHeart);
        }
    }
}

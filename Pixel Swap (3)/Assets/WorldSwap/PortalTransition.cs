using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixelSwap
{
    internal sealed class PortalTransition : MonoBehaviour
    {
        private const int Columns = 24;
        private const int Rows = 14;
        private static PortalTransition active;
        private float cover;
        private string destination;
        private bool waitingForHero;
        private bool revealed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => active = null;

        internal static void Begin(SwapHero hero, string scenePath, Vector3 doorway, bool clearsRift)
        {
            if (active != null)
                return;
            if (!Application.CanStreamedLevelBeLoaded(scenePath))
            {
                Debug.LogError($"Pixel Swap: impossible de charger {scenePath}. Verifier la liste de scenes du Build Profile.");
                return;
            }

            GameObject root = new GameObject("Portal Pixel Wipe");
            active = root.AddComponent<PortalTransition>();
            DontDestroyOnLoad(root);
            active.destination = scenePath;
            active.StartCoroutine(active.Travel(hero, doorway, clearsRift));
        }

        internal static bool TryGetArrival(string sceneName, out PortalTransition transition)
        {
            transition = active;
            return transition != null && transition.waitingForHero && !transition.revealed &&
                sceneName == transition.destination;
        }

        internal void Reveal(SwapHero hero)
        {
            revealed = true;
            hero.PrepareArrival();
            StartCoroutine(Open(hero));
        }

        private IEnumerator Travel(SwapHero hero, Vector3 doorway, bool clearsRift)
        {
            yield return hero.EnterPortal(doorway);
            yield return AnimateCover(1f, .28f);
            waitingForHero = true;
            AsyncOperation operation = SceneManager.LoadSceneAsync(destination, LoadSceneMode.Single);
            if (operation == null)
            {
                hero.RestoreAfterCancelledPortal();
                yield return AnimateCover(0f, .2f);
                Destroy(gameObject);
                yield break;
            }

            if (clearsRift) SwapHero.RiftCleared = true;
            yield return operation;
            // A missing receiver must never leave the screen covered.
            yield return null;
            if (!revealed)
            {
                // The training scene has a static hero until the team wires its 2D controller.
                if (!clearsRift)
                    Debug.LogError($"Pixel Swap: aucun personnage de transition trouve dans {destination}.");
                yield return AnimateCover(0f, .25f);
                Destroy(gameObject);
            }
        }

        private IEnumerator Open(SwapHero hero)
        {
            Coroutine exit = StartCoroutine(hero.ExitPortal());
            yield return AnimateCover(0f, .32f);
            yield return exit;
            Destroy(gameObject);
        }

        private IEnumerator AnimateCover(float end, float duration)
        {
            float start = cover;
            for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
            {
                cover = Mathf.SmoothStep(start, end, time / duration);
                yield return null;
            }
            cover = end;
        }

        private void OnGUI()
        {
            if (cover <= 0f || Event.current.type != EventType.Repaint)
                return;

            GUI.depth = -1000;
            Color previous = GUI.color;
            float dx = (float)Screen.width / Columns;
            float dy = (float)Screen.height / Rows;
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    float threshold = (col + row + ((col * 17 + row * 11) % 8) * .7f) / (Columns + Rows + 5f);
                    if (threshold > cover)
                        continue;
                    float edge = cover - threshold;
                    GUI.color = edge < .035f ? new Color(.93f, .45f, .88f)
                        : edge < .085f ? new Color(.35f, .22f, .65f) : new Color(.075f, .045f, .13f);
                    GUI.DrawTexture(new Rect(Mathf.Floor(col * dx), Mathf.Floor(row * dy),
                        Mathf.Ceil(dx) + 1f, Mathf.Ceil(dy) + 1f), Texture2D.whiteTexture);
                }
            }
            GUI.color = previous;
        }

        private void OnDestroy()
        {
            if (active == this) active = null;
        }
    }
}

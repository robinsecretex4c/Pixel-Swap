using UnityEngine;

namespace PixelSwap
{
    public sealed class WorldPortal : MonoBehaviour
    {
        [SerializeField] private SwapHero hero;
        [SerializeField] private string destinationScene;
        [SerializeField] private Transform doorway;
        [SerializeField] private Transform pulse;
        [SerializeField] private bool clearsRift;
        [SerializeField] private RiftBoss bossToDefeat;
        [SerializeField, Min(.1f)] private float radius = .72f;

        private Vector3 pulseScale;
        private bool canRetry = true;

        private void Awake()
        {
            if (pulse != null) pulseScale = pulse.localScale;
        }

        private void Update()
        {
            if (pulse != null)
            {
                float size = 1f + Mathf.Sin(Time.time * 4.4f) * .07f;
                pulse.localScale = Vector3.Scale(pulseScale, new Vector3(size, size, 1f));
            }

            if (hero == null || doorway == null || !hero.CanEnterPortal || (hero.FlatWorld && SwapHero.RiftCleared) ||
                (bossToDefeat != null && !bossToDefeat.IsDefeated))
                return;

            Vector3 difference = hero.transform.position - doorway.position;
            bool inside = Mathf.Abs(difference.y) < .85f &&
                new Vector2(difference.x, difference.z).sqrMagnitude <= radius * radius;
            if (!inside)
            {
                canRetry = true;
                return;
            }

            if (canRetry)
            {
                canRetry = false;
                PortalTransition.Begin(hero, destinationScene, doorway.position, clearsRift);
            }
        }
    }
}

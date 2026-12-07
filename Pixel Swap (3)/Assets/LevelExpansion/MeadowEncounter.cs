using UnityEngine;

namespace PixelSwap
{
    public sealed class MeadowEncounter : MonoBehaviour
    {
        [SerializeField] private Transform checkpoint;
        [SerializeField] private Collider2D[] enemies;

        private void Update()
        {
            if (SwapHero.Current is not MeadowHeroAnimation hero || hero.IsTransitioning) return;
            if (checkpoint && Vector2.Distance(hero.transform.position, checkpoint.position) < 1.15f)
            {
                hero.SetCheckpoint(checkpoint.position);
                checkpoint = null;
            }

            var body = hero.GetComponent<Collider2D>();
            foreach (var enemy in enemies)
                if (enemy && enemy.enabled && enemy.Distance(body).isOverlapped)
                    hero.TryDamage(enemy.transform.position);
        }
    }
}

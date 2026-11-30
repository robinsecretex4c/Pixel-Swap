using UnityEngine;

namespace PixelSwap
{
    public sealed class LevelGoal : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer icon;
        private bool celebrated;

        private void Update()
        {
            if (!SwapHero.RiftCleared) return;
            icon.enabled = true;
            SwapHero hero = SwapHero.Current;
            if (celebrated || hero == null || hero.IsTransitioning ||
                (hero.transform.position - transform.position).sqrMagnitude > 1.8f)
                return;
            celebrated = true;
            hero.SetCheckpoint(transform.position);
            Feedback.Play(GameCue.Clear, transform.position + Vector3.up);
        }
    }
}

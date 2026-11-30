using UnityEngine;

namespace PixelSwap
{
    public sealed class LevelCheckpoint : MonoBehaviour
    {
        [SerializeField] private SwapHero hero;
        private bool reached;

        private void Update()
        {
            if (reached || hero == null || hero.IsTransitioning || hero.Hearts <= 0) return;
            Vector3 delta = hero.transform.position - transform.position;
            if (Mathf.Abs(delta.y) > .9f || new Vector2(delta.x, delta.z).sqrMagnitude > 1.6f)
                return;
            reached = true;
            hero.SetCheckpoint(transform.position);
            Feedback.Play(GameCue.Arrive, transform.position + Vector3.up * .5f);
        }
    }
}

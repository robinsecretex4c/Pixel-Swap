using UnityEngine;

namespace PixelSwap
{
    public sealed class MeadowSceneryMotion : MonoBehaviour
    {
        public enum Pattern { Parallax, Cloud, Bird, Water }

        [SerializeField] private Pattern pattern;
        [SerializeField] private Transform view;
        [SerializeField] private Vector2 parallax;
        [SerializeField] private float phase;
        private Vector3 origin;
        private Vector3 originalScale;
        private Quaternion originalRotation;
        private SpriteRenderer sprite;
        private Color originalColor;

        private void Awake()
        {
            origin = transform.localPosition;
            originalScale = transform.localScale;
            originalRotation = transform.localRotation;
            if (TryGetComponent(out sprite)) originalColor = sprite.color;
        }

        private void LateUpdate()
        {
            float t = Time.time + phase;
            switch (pattern)
            {
                case Pattern.Parallax:
                    if (view)
                        transform.localPosition = origin + new Vector3(
                            (view.position.x - 2f) * parallax.x, (view.position.y - 2f) * parallax.y);
                    break;
                case Pattern.Cloud:
                    transform.localPosition = origin + new Vector3(Mathf.Sin(t * .13f) * 2.7f, Mathf.Sin(t * .3f) * .16f);
                    break;
                case Pattern.Bird:
                    float orbit = t * .63f;
                    float flap = Mathf.Sin(t * 15f);
                    transform.localPosition = origin + new Vector3(Mathf.Sin(orbit) * 4.6f,
                        Mathf.Sin(t * 1.05f) * .5f + flap * .055f);
                    transform.localScale = new Vector3(originalScale.x,
                        originalScale.y * (.86f + flap * .14f), originalScale.z);
                    transform.localRotation = originalRotation * Quaternion.Euler(0, 0, Mathf.Cos(orbit) * 6f);
                    if (sprite) sprite.flipX = Mathf.Cos(orbit) > 0;
                    break;
                case Pattern.Water:
                    transform.localScale = new Vector3(originalScale.x * (1f + Mathf.Sin(t * 4f) * .035f),
                        originalScale.y, originalScale.z);
                    if (sprite) sprite.color = Color.Lerp(originalColor * .86f, originalColor, .5f + Mathf.Sin(t * 3f) * .5f);
                    break;
            }
        }
    }
}

using UnityEngine;

namespace PixelSwap
{
    [RequireComponent(typeof(Camera))]
    public sealed class MeadowCamera : MonoBehaviour
    {
        [SerializeField] private Transform follow;
        [SerializeField] private Transform sky;
        [SerializeField] private Transform mountains;
        [SerializeField] private Transform treetops;
        [SerializeField] private Transform foreground;
        private float velocity;

        private void LateUpdate()
        {
            float desired = Mathf.Clamp(follow.position.x - 3.2f, 5.2f, 58.2f);
            Vector3 position = transform.position;
            position.x = Mathf.SmoothDamp(position.x, desired, ref velocity, .17f);
            position.y = Mathf.Lerp(position.y, Mathf.Clamp(2.4f + follow.position.y * .24f, 2.1f, 3.7f), Time.deltaTime * 4f);
            transform.position = position;
            SetX(sky, 16f + position.x * .57f);
            SetX(mountains, 10f + position.x * .76f);
            SetX(treetops, 5f + position.x * .9f);
            if (foreground != null) SetX(foreground, -position.x * .16f);
            transform.position += Feedback.ShakeOffset;
        }

        private static void SetX(Transform layer, float x)
        {
            Vector3 p = layer.position;
            p.x = x;
            layer.position = p;
        }
    }
}

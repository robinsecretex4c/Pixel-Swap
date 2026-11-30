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
        private float velocity;

        private void LateUpdate()
        {
            float desired = Mathf.Clamp(follow.position.x + 3.1f, 7.7f, 43.1f);
            Vector3 position = transform.position;
            position.x = Mathf.SmoothDamp(position.x, desired, ref velocity, .19f);
            transform.position = position;
            SetX(sky, 16f + position.x * .57f);
            SetX(mountains, 10f + position.x * .76f);
            SetX(treetops, 5f + position.x * .9f);
        }

        private static void SetX(Transform layer, float x)
        {
            Vector3 p = layer.position;
            p.x = x;
            layer.position = p;
        }
    }
}

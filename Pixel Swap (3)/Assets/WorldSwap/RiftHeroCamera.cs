using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelSwap
{
    [RequireComponent(typeof(Camera))]
    public sealed class RiftHeroCamera : MonoBehaviour
    {
        [SerializeField] private Transform follow;
        [SerializeField, Min(1f)] private float distance = 4.8f;
        [SerializeField] private float startYaw = 24f;
        [SerializeField] private float startPitch = 28f;

        private Vector3 velocity;
        private float yaw;
        private float pitch;

        public float Yaw => yaw;

        private void Awake()
        {
            yaw = startYaw;
            pitch = startPitch;
        }

        private void LateUpdate()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 orbit = mouse.delta.ReadValue() * .16f;
                yaw += orbit.x;
                pitch = Mathf.Clamp(pitch - orbit.y, 13f, 55f);
            }

            Vector2 stick = Gamepad.current == null ? Vector2.zero : Gamepad.current.rightStick.ReadValue();
            yaw += stick.x * Time.deltaTime * 110f;
            pitch = Mathf.Clamp(pitch - stick.y * Time.deltaTime * 75f, 13f, 55f);
            if (SwapInput.ResetPressed)
            {
                yaw = startYaw;
                pitch = startPitch;
            }

            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = follow.position + Vector3.up * 1.38f;
            Vector3 offset = orbitRotation * Vector3.back;
            transform.position = Vector3.SmoothDamp(transform.position, focus + offset * distance + Feedback.ShakeOffset, ref velocity, .12f);
            transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
        }
    }
}

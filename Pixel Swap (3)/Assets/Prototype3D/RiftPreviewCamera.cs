using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelSwap.Prototype3D
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class RiftPreviewCamera : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float speed = 8f;
        [SerializeField, Min(0.01f)] private float mouseSensitivity = 0.16f;

        private Vector3 startPosition;
        private Quaternion startRotation;
        private float yaw;
        private float pitch;

        private void Awake()
        {
            startPosition = transform.position;
            startRotation = transform.rotation;
            ReadAngles();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                transform.SetPositionAndRotation(startPosition, startRotation);
                ReadAngles();
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;
                yaw += delta.x;
                pitch = Mathf.Clamp(pitch - delta.y, -85f, 85f);
                transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            }

            if (keyboard == null)
                return;

            // Key controls use physical positions, so WASD also covers AZERTY ZQSD.
            float x = Axis(keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed,
                keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
            float z = Axis(keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed,
                keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed);
            float y = Axis(keyboard.spaceKey.isPressed, keyboard.ctrlKey.isPressed);
            Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            Vector3 direction = Vector3.ClampMagnitude(x * right + y * Vector3.up + z * forward, 1f);
            float multiplier = keyboard.shiftKey.isPressed ? 2.5f : 1f;
            transform.position += direction * (speed * multiplier * Time.unscaledDeltaTime);
        }

        private void ReadAngles()
        {
            Vector3 angles = transform.eulerAngles;
            yaw = angles.y;
            pitch = Mathf.DeltaAngle(0f, angles.x);
        }

        private static float Axis(bool positive, bool negative)
        {
            return (positive ? 1f : 0f) - (negative ? 1f : 0f);
        }
    }
}

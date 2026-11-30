using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelSwap
{
    internal static class SwapInput
    {
        public static Vector2 Move()
        {
            Keyboard keys = Keyboard.current;
            Vector2 keyboard = keys == null ? Vector2.zero : new Vector2(
                Axis(keys.dKey.isPressed || keys.rightArrowKey.isPressed, keys.aKey.isPressed || keys.leftArrowKey.isPressed),
                Axis(keys.wKey.isPressed || keys.upArrowKey.isPressed, keys.sKey.isPressed || keys.downArrowKey.isPressed));
            Gamepad pad = Gamepad.current;
            Vector2 stick = pad == null ? Vector2.zero : pad.leftStick.ReadValue();
            return Vector2.ClampMagnitude(keyboard.sqrMagnitude > stick.sqrMagnitude ? keyboard : stick, 1f);
        }

        public static bool JumpPressed => Keyboard.current?.spaceKey.wasPressedThisFrame == true ||
            Gamepad.current?.buttonSouth.wasPressedThisFrame == true;

        public static bool DashPressed => Keyboard.current?.shiftKey.wasPressedThisFrame == true ||
            Gamepad.current?.buttonWest.wasPressedThisFrame == true;

        public static bool ResetPressed => Keyboard.current?.rKey.wasPressedThisFrame == true;

        private static float Axis(bool positive, bool negative) => (positive ? 1f : 0f) - (negative ? 1f : 0f);
    }
}

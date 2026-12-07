using UnityEngine;
using UnityEngine.InputSystem;

namespace PixelSwap
{
    public sealed class SketchPauseMenu : MonoBehaviour
    {
        [SerializeField] private Texture2D backdrop;
        [SerializeField] private Texture2D logo;
        [SerializeField] private Texture2D resume;
        [SerializeField] private Texture2D settings;
        [SerializeField] private Texture2D quit;
        private bool open;
        private bool controls;
        private float timeScale;

        private void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;
            if (open) Close();
            else if (SwapHero.Current != null && !SwapHero.Current.IsTransitioning)
            {
                open = true;
                timeScale = Time.timeScale;
                Time.timeScale = 0f;
            }
        }

        private void OnGUI()
        {
            if (!open) return;
            GUI.depth = -100;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backdrop);
            float width = Mathf.Min(300f, Screen.width * .55f, Screen.height * .44f);
            float x = (Screen.width - width) / 2f;
            float y = (Screen.height - width * 1.65f) / 2f;
            GUI.DrawTexture(new Rect(x, y, width, width / 2f), logo);
            y += width * .51f;
            if (controls)
            {
                GUI.Label(new Rect(x, y, width, 54), "Espace : saut et double saut\nMaj : dash   ·   R : retour au spawn");
                if (GUI.Button(new Rect(x, y + 60f, width, 36f), "Retour")) controls = false;
                return;
            }
            if (ImageButton(x, y, width, resume)) Close();
            if (ImageButton(x, y + width * .37f, width, settings)) controls = true;
            if (ImageButton(x, y + width * .74f, width, quit))
            {
                Close();
                Application.Quit();
            }
        }

        private static bool ImageButton(float x, float y, float width, Texture2D texture)
        {
            Rect rect = new Rect(x, y, width, width * .36f);
            GUI.DrawTexture(rect, texture);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        private void Close()
        {
            if (!open) return;
            open = controls = false;
            Time.timeScale = timeScale;
        }

        private void OnDisable() => Close();
    }
}


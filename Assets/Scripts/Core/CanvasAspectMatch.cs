using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>
    /// Keeps the whole 1080x1920 design height on screen for wide screens (iPad, tablets):
    /// there the Canvas Scaler matches height, so the layout only gains space at the sides.
    /// Phones (as tall as the design or taller) keep the scaler's own match value, so they look unchanged.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(CanvasScaler))]
    public class CanvasAspectMatch : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] float phoneMatch = 0.5f;

        CanvasScaler scaler;
        Vector2 lastScreen;

        void OnEnable()
        {
            scaler = GetComponent<CanvasScaler>();
            Apply();
        }

        void Update()
        {
            if (lastScreen.x != Screen.width || lastScreen.y != Screen.height) Apply();
        }

        void Apply()
        {
            lastScreen = new Vector2(Screen.width, Screen.height);
            if (scaler == null || lastScreen.y <= 0f) return;
            Vector2 design = scaler.referenceResolution;
            bool wider = lastScreen.x / lastScreen.y > design.x / design.y + 0.001f;
            scaler.matchWidthOrHeight = wider ? 1f : phoneMatch;
        }
    }
}

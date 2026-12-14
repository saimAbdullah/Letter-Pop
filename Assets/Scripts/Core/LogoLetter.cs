using TMPro;
using UnityEngine;

namespace LetterPop
{
    /// <summary>Styles a TMP text like the "Letter POP" logo: chunky font, one bright colour with a lighter glossy top.</summary>
    public static class LogoLetter
    {
        static readonly Color[] Palette =
        {
            new Color32(0xF5, 0x4E, 0x94, 255), new Color32(0xF7, 0x84, 0x2A, 255), new Color32(0xF8, 0xC0, 0x1E, 255),
            new Color32(0x47, 0xBE, 0x45, 255), new Color32(0x2F, 0x9C, 0xEE, 255), new Color32(0x8E, 0x5C, 0xE6, 255),
        };

        /// <summary>Logo colour for the i-th letter/number (wraps).</summary>
        public static Color ColorAt(int i) => Palette[((i % Palette.Length) + Palette.Length) % Palette.Length];

        public static void Apply(TMP_Text text, Color color, TMP_FontAsset font, Material material)
        {
            if (font != null) text.font = font;
            if (material != null) text.fontSharedMaterial = material;
            Color top = Color.Lerp(color, Color.white, 0.35f);
            text.color = Color.white;
            text.enableVertexGradient = true;
            text.colorGradient = new VertexGradient(top, top, color, color);
            text.alignment = TextAlignmentOptions.CenterGeoAligned;
            // Two-digit numbers must stay on one line even when wider than their box.
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
        }
    }
}

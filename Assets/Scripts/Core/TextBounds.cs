using TMPro;
using UnityEngine;

namespace LetterPop
{
    /// <summary>Where the visible characters of a TextMeshPro text are, in world space (screen pixels on an overlay canvas).</summary>
    public static class TextBounds
    {
        /// <summary>Centre and height of the visible characters; with <paramref name="lastOnly"/> only the last one.</summary>
        public static bool TryGet(TMP_Text text, bool lastOnly, out Vector3 centre, out float height)
        {
            centre = default;
            height = 0f;
            if (text == null || !text.isActiveAndEnabled) return false;
            text.ForceMeshUpdate();
            var info = text.textInfo;
            var rt = text.rectTransform;
            bool found = false;
            Vector3 min = Vector3.zero, max = Vector3.zero;
            for (int i = info.characterCount - 1; i >= 0; i--)
            {
                var c = info.characterInfo[i];
                if (!c.isVisible) continue;
                Vector3 lo = rt.TransformPoint(c.bottomLeft), hi = rt.TransformPoint(c.topRight);
                if (!found) { min = lo; max = hi; found = true; }
                else { min = Vector3.Min(min, lo); max = Vector3.Max(max, hi); }
                if (lastOnly) break;
            }
            if (!found) return false;
            centre = (min + max) * 0.5f;
            height = max.y - min.y;
            return true;
        }
    }
}

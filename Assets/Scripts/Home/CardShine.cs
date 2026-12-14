using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>
    /// Tap feedback for a Home category card: its border lights up with a glow and sparkles twinkle around the edge.
    /// </summary>
    public class CardShine : MonoBehaviour
    {
        [SerializeField] Image glow;
        [SerializeField] RectTransform[] sparkles;
        [SerializeField] float duration = 0.55f;
        [SerializeField] Color glowColor = new Color(1f, 0.97f, 0.75f, 1f);

        Coroutine running;

        void Awake() => Hide();

        public void Play()
        {
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(Shine());
        }

        void Hide()
        {
            glow.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0f);
            foreach (var s in sparkles) s.localScale = Vector3.zero;
        }

        IEnumerator Shine()
        {
            var glowRt = glow.rectTransform;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                // Glow flashes on, pulses once, then fades a little (the screen changes right after).
                float a = k < 0.15f ? k / 0.15f : 0.75f + 0.25f * Mathf.Cos((k - 0.15f) * Mathf.PI * 3f);
                glow.color = new Color(glowColor.r, glowColor.g, glowColor.b, a);
                glowRt.localScale = Vector3.one * (1f + 0.03f * Mathf.Sin(k * Mathf.PI));

                // Sparkles pop one after another around the border, spinning as they twinkle.
                for (int i = 0; i < sparkles.Length; i++)
                {
                    float start = i * 0.5f / sparkles.Length * 0.6f;
                    float local = Mathf.Clamp01((k - start) / 0.45f);
                    float s = Mathf.Sin(local * Mathf.PI);
                    sparkles[i].localScale = Vector3.one * s;
                    sparkles[i].localRotation = Quaternion.Euler(0f, 0f, local * 90f);
                }
                yield return null;
            }
            running = null;
        }
    }
}

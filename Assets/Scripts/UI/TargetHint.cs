using System.Collections;
using TMPro;
using UnityEngine;

namespace LetterPop
{
    /// <summary>
    /// Hint under the header picture at level start, e.g. "Catch the letter B".
    /// Pops in, stays a few seconds, then either shrinks to just the target ("B") and stays until the level ends,
    /// or (without a short message) fades away.
    /// </summary>
    public class TargetHint : MonoBehaviour
    {
        [SerializeField] TMP_Text text;
        [SerializeField] CanvasGroup group;
        [SerializeField] float popIn = 0.35f;
        [SerializeField] float hold = 3f;
        [SerializeField] float fadeOut = 0.5f;

        Coroutine running;

        void Awake() => group.alpha = 0f;

        /// <summary>Shows <paramref name="message"/>, then after a while only <paramref name="shortMessage"/> (null = nothing).</summary>
        public void Show(string message, string shortMessage)
        {
            text.text = message;
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(Play(shortMessage));
        }

        public void Hide()
        {
            if (running != null) StopCoroutine(running);
            running = null;
            group.alpha = 0f;
        }

        /// <summary>Screen position and height (pixels) of the last letter shown, i.e. the target.</summary>
        public bool TryGetTarget(out Vector3 position, out float height)
        {
            position = default;
            height = 0f;
            return group.alpha > 0f && TextBounds.TryGet(text, true, out position, out height);
        }

        IEnumerator Play(string shortMessage)
        {
            var rt = (RectTransform)transform;
            group.alpha = 1f;
            yield return Pop(rt);

            yield return new WaitForSeconds(hold);

            // Shrink away, then come back with only the target letter.
            for (float t = 0f; t < fadeOut; t += Time.deltaTime)
            {
                float k = t / fadeOut;
                group.alpha = 1f - k;
                rt.localScale = Vector3.one * Mathf.Lerp(1f, 0.8f, k);
                yield return null;
            }
            group.alpha = 0f;
            rt.localScale = Vector3.one;
            if (shortMessage != null)
            {
                text.text = shortMessage;
                yield return Pop(rt);
            }
            running = null;
        }

        IEnumerator Pop(RectTransform rt)
        {
            group.alpha = 1f;
            for (float t = 0f; t < popIn; t += Time.deltaTime)
            {
                float k = t / popIn;
                float s = k < 0.7f ? Mathf.SmoothStep(0f, 1.1f, k / 0.7f) : Mathf.Lerp(1.1f, 1f, (k - 0.7f) / 0.3f);
                rt.localScale = Vector3.one * s;
                yield return null;
            }
            rt.localScale = Vector3.one;
        }
    }
}

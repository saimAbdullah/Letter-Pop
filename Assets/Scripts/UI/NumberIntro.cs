using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>
    /// Level start: the level's target pops in big at the centre (a number in a coloured circle, or the object picture
    /// in Alphabets), is spoken, then shrinks and flies into its place in the header.
    /// </summary>
    public class NumberIntro : MonoBehaviour
    {
        [SerializeField] RectTransform root;
        [SerializeField] Image circle;
        [SerializeField] TMP_Text label;
        [SerializeField] Image picture;
        [SerializeField] TMP_FontAsset logoFont;
        [SerializeField] Material logoMaterial;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip popClip;

        [Header("Timing (seconds)")]
        [SerializeField] float popIn = 0.4f;
        [SerializeField] float minHold = 1.0f;
        [SerializeField] float fly = 0.55f;
        [SerializeField] float caughtHop = 0.35f;
        [Tooltip("Background music volume factor while the voice plays.")]
        [SerializeField, Range(0f, 1f)] float musicDuck = 0.4f;
        [SerializeField] float caughtRise = 0.6f;
        [SerializeField] float caughtHold = 1.1f;

        float labelSize;

        void Awake()
        {
            labelSize = label.fontSize;
            root.gameObject.SetActive(false);
        }

        /// <summary>Full-size label, made smaller when the text (e.g. a sum) would not fit across the screen.</summary>
        void FitLabel()
        {
            if (labelSize <= 0f) labelSize = label.fontSize;
            label.fontSize = labelSize;
            float maxWidth = ((RectTransform)root.parent).rect.width * 0.9f;
            float width = label.GetPreferredValues(label.text).x;
            if (width > maxWidth) label.fontSize = labelSize * maxWidth / width;
        }

        /// <summary>Plays the intro; <paramref name="target"/> is hidden until the number lands on it.</summary>
        public IEnumerator Play(string number, Color color, AudioClip voice, RectTransform target) => Play(number, color, null, voice, target);

        /// <summary>With a <paramref name="sprite"/> the picture is shown instead of the coloured circle and text.</summary>
        public IEnumerator Play(string text, Color color, Sprite sprite, AudioClip voice, RectTransform target)
        {
            // A sum ("2 + 3 = ?") lands on the header text itself, so measure it before the header is hidden.
            bool toText = false;
            Vector3 textCentre = default;
            float textHeight = 0f;
            if (text != null && text.Length > 2)
                toText = TextBounds.TryGet(target.GetComponentInChildren<TMP_Text>(), false, out textCentre, out textHeight);
            target.gameObject.SetActive(false);
            bool showPicture = sprite != null && picture != null;
            // Letters and numbers use the logo style, no circle.
            circle.enabled = false;
            label.gameObject.SetActive(!showPicture);
            if (!showPicture) LogoLetter.Apply(label, color, logoFont, logoMaterial);
            if (picture != null) picture.gameObject.SetActive(showPicture);
            if (showPicture) picture.sprite = sprite;
            label.text = text;
            if (!showPicture) FitLabel();
            root.position = ((RectTransform)root.parent).position;
            root.localScale = Vector3.zero;
            root.gameObject.SetActive(true);

            if (audioSource != null && popClip != null) audioSource.PlayOneShot(popClip);
            for (float t = 0f; t < popIn; t += Time.deltaTime)
            {
                float k = t / popIn;
                // Overshoot then settle: 0 → 1.15 → 1.
                float s = k < 0.7f ? Mathf.SmoothStep(0f, 1.15f, k / 0.7f) : Mathf.Lerp(1.15f, 1f, (k - 0.7f) / 0.3f);
                root.localScale = Vector3.one * s;
                yield return null;
            }
            root.localScale = Vector3.one;

            float hold = minHold;
            var music = MusicPlayer.Current;
            float musicVolume = music != null ? music.volume : 0f;
            if (audioSource != null && voice != null)
            {
                audioSource.PlayOneShot(voice);
                hold = Mathf.Max(minHold, voice.length + 0.2f);
                // Quieter music while the voice speaks so the child hears it clearly.
                if (music != null) music.volume = musicVolume * musicDuck;
            }
            yield return new WaitForSeconds(hold);
            if (music != null) music.volume = musicVolume;

            Vector3 from = root.position, to = target.position;
            float endScale = target.rect.width / root.rect.width;
            if (toText && TextBounds.TryGet(label, false, out _, out float ownHeight) && ownHeight > 0f)
            {
                endScale = textHeight / ownHeight;
                to = textCentre;
            }
            for (float t = 0f; t < fly; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / fly);
                // Slight arc so it feels thrown, not slid.
                root.position = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * root.rect.height * 0.15f * root.lossyScale.y;
                root.localScale = Vector3.one * Mathf.Lerp(1f, endScale, k);
                yield return null;
            }
            root.gameObject.SetActive(false);
            target.gameObject.SetActive(true);
        }

        /// <summary>
        /// After a correct catch: the target letter leaves the hint at <paramref name="start"/> (screen pixels,
        /// <paramref name="startHeight"/> tall), flies to the centre growing big, holds, then shrinks away.
        /// </summary>
        public IEnumerator ShowCaught(string text, Color color, Vector3 start, float startHeight)
        {
            circle.enabled = false;
            if (picture != null) picture.gameObject.SetActive(false);
            label.gameObject.SetActive(true);
            LogoLetter.Apply(label, color, logoFont, logoMaterial);
            label.text = text;
            FitLabel();

            // The HUD canvas is Screen Space Overlay, so its world space is screen pixels.
            start.z = root.position.z;
            Vector3 centre = ((RectTransform)root.parent).position;
            float unit = root.rect.height * root.lossyScale.y; // full-size letter height in screen pixels
            // Start exactly as big as the hint's letter: measure our own letter at full size the same way.
            root.localScale = Vector3.one;
            root.localRotation = Quaternion.identity;
            root.gameObject.SetActive(true); // TMP only lays out active text
            label.ForceMeshUpdate();
            float own = unit;
            if (label.textInfo.characterCount > 0)
            {
                var c = label.textInfo.characterInfo[0];
                own = label.rectTransform.TransformPoint(c.topRight).y - label.rectTransform.TransformPoint(c.bottomLeft).y;
            }
            float from = Mathf.Clamp(startHeight / Mathf.Max(1f, own), 0.05f, 1f);
            Vector3 hop = start + Vector3.up * startHeight * 0.4f;

            root.position = start;
            root.localScale = Vector3.one * from;
            root.localRotation = Quaternion.identity;
            root.gameObject.SetActive(true);
            if (audioSource != null && popClip != null) audioSource.PlayOneShot(popClip);

            // 1) A little jump out of the hint.
            for (float t = 0f; t < caughtHop; t += Time.deltaTime)
            {
                float k = t / caughtHop;
                float up = Mathf.Sin(k * Mathf.PI); // up and back down
                root.position = Vector3.Lerp(start, hop, up);
                root.localScale = Vector3.one * from * (1f + 0.35f * up);
                root.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(k * Mathf.PI * 2f) * 10f);
                yield return null;
            }
            hop = start;

            // 2) Fly to the centre on a curve, growing big with a small overshoot.
            for (float t = 0f; t < caughtRise; t += Time.deltaTime)
            {
                float k = t / caughtRise;
                float m = Mathf.SmoothStep(0f, 1f, k);
                root.position = Vector3.Lerp(hop, centre, m) + Vector3.right * Mathf.Sin(m * Mathf.PI) * unit * 0.25f;
                float s = k < 0.8f ? Mathf.Lerp(from, 1.12f, Mathf.SmoothStep(0f, 1f, k / 0.8f)) : Mathf.Lerp(1.12f, 1f, (k - 0.8f) / 0.2f);
                root.localScale = Vector3.one * s;
                root.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(m * Mathf.PI) * -12f);
                yield return null;
            }
            root.position = centre;
            root.localScale = Vector3.one;
            root.localRotation = Quaternion.identity;

            yield return new WaitForSeconds(caughtHold);

            for (float t = 0f; t < 0.25f; t += Time.deltaTime)
            {
                root.localScale = Vector3.one * Mathf.Lerp(1f, 0f, Mathf.SmoothStep(0f, 1f, t / 0.25f));
                yield return null;
            }
            root.gameObject.SetActive(false);
            root.localScale = Vector3.one;
        }
    }
}

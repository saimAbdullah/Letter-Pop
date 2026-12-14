using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>
    /// End-of-level moment: shows the object picture, spells its word letter by letter
    /// (each with a rising pop), then shows "A for Apple" and plays the voice clip if there is one.
    /// </summary>
    public class SpellingReveal : MonoBehaviour
    {
        [SerializeField] GameObject root;
        [SerializeField] CanvasGroup group;
        [SerializeField] Image picture;
        [SerializeField] RectTransform lettersRow;
        [SerializeField] TMP_Text letterTemplate;
        [SerializeField] TMP_Text caption;

        [Header("Audio")]
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip letterPop;
        [Tooltip("Background music volume factor while the voice line plays.")]
        [SerializeField, Range(0f, 1f)] float musicDuck = 0.3f;

        [Header("Timing (seconds)")]
        [SerializeField] float fadeIn = 0.25f;
        [SerializeField] float letterInterval = 0.38f;
        [SerializeField] float captionDelay = 0.3f;
        [SerializeField] float holdAfter = 1.6f;

        [Header("Look")]
        [SerializeField] float maxLetterSize = 150f;
        [SerializeField] float maxRowWidth = 900f;
        [SerializeField] Color[] letterColors =
        {
            new Color32(0xF2, 0x5C, 0x54, 255), new Color32(0xFF, 0x8A, 0x3D, 255), new Color32(0xF5, 0xB7, 0x00, 255),
            new Color32(0x4C, 0xB8, 0x48, 255), new Color32(0x4F, 0xA3, 0xE8, 255), new Color32(0xA3, 0x74, 0xE8, 255),
        };

        // Rising major pentatonic, one step per letter.
        static readonly int[] Steps = { 0, 2, 4, 7, 9, 12, 14, 16, 19, 21 };

        readonly List<TMP_Text> letters = new List<TMP_Text>();

        void Awake()
        {
            letterTemplate.gameObject.SetActive(false);
            root.SetActive(false);
        }

        public IEnumerator Play(string word, char letter, Sprite pictureSprite, AudioClip voice)
        {
            string shown = word.ToUpperInvariant();
            picture.sprite = pictureSprite;
            picture.gameObject.SetActive(pictureSprite != null);
            caption.text = letter + " for " + word;
            caption.gameObject.SetActive(false);
            BuildLetters(shown);

            root.SetActive(true);
            yield return Fade(0f, 1f, fadeIn);
            if (pictureSprite != null) yield return Pop(picture.rectTransform, 0.3f);

            int step = 0;
            for (int i = 0; i < letters.Count; i++)
            {
                if (!char.IsLetter(shown[i])) { letters[i].gameObject.SetActive(true); continue; }
                letters[i].gameObject.SetActive(true);
                StartCoroutine(Pop(letters[i].rectTransform, 0.3f));
                PlayPop(step++);
                yield return new WaitForSecondsRealtime(letterInterval);
            }

            yield return new WaitForSecondsRealtime(captionDelay);
            caption.gameObject.SetActive(true);
            StartCoroutine(Pop(caption.rectTransform, 0.35f));
            float voiceLength = 0f;
            if (voice != null && audioSource != null)
            {
                audioSource.pitch = 1f;
                audioSource.PlayOneShot(voice);
                voiceLength = voice.length;
            }
            var music = MusicPlayer.Current;
            float musicVolume = music != null ? music.volume : 0f;
            if (music != null && voice != null) music.volume = musicVolume * musicDuck;
            yield return new WaitForSecondsRealtime(voiceLength + 0.1f);
            if (music != null) music.volume = musicVolume;
            yield return new WaitForSecondsRealtime(Mathf.Max(0.3f, holdAfter - voiceLength));

            yield return Fade(1f, 0f, fadeIn);
            root.SetActive(false);
        }

        void BuildLetters(string word)
        {
            foreach (var l in letters) Destroy(l.gameObject);
            letters.Clear();

            int n = word.Length;
            float size = Mathf.Min(maxLetterSize, maxRowWidth / Mathf.Max(1, n) / 0.72f);
            float step = size * 0.72f;
            for (int i = 0; i < n; i++)
            {
                var t = Instantiate(letterTemplate, lettersRow);
                t.text = word[i].ToString();
                t.fontSize = size;
                t.color = i == 0 ? letterColors[0] : letterColors[1 + (i - 1) % (letterColors.Length - 1)];
                t.rectTransform.anchoredPosition = new Vector2((i - (n - 1) * 0.5f) * step, 0f);
                t.rectTransform.localScale = Vector3.zero;
                t.gameObject.SetActive(false);
                letters.Add(t);
            }
        }

        void PlayPop(int step)
        {
            if (audioSource == null || letterPop == null) return;
            audioSource.pitch = Mathf.Pow(2f, Steps[Mathf.Min(step, Steps.Length - 1)] / 12f) * 0.75f;
            audioSource.PlayOneShot(letterPop);
        }

        IEnumerator Fade(float from, float to, float duration)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
            group.alpha = to;
        }

        static IEnumerator Pop(Transform target, float duration)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float x = t / duration;
                const float c1 = 1.70158f, c3 = c1 + 1f;
                target.localScale = Vector3.one * (1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f));
                yield return null;
            }
            target.localScale = Vector3.one;
        }
    }
}

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>Gameplay HUD: level pill, star counter, +1 / combo popups, pause, level-complete and try-again panels.</summary>
    public class GameHud : MonoBehaviour
    {
        [SerializeField] TMP_Text levelText;
        [SerializeField] TMP_Text pointsText;
        [SerializeField] Image soundButton;

        [Header("Popups")]
        [SerializeField] RectTransform fxLayer;
        [SerializeField] RectTransform plusOneTemplate;
        [SerializeField] RectTransform comboBubble;
        [SerializeField] TMP_Text comboText;

        [Header("Panels")]
        [SerializeField] GameObject pausePanel;
        [SerializeField] GameObject completePanel;
        [SerializeField] TMP_Text completeWord;
        [SerializeField] Image[] completeStars;
        [SerializeField] Color starOff = new Color(0.25f, 0.3f, 0.45f, 0.35f);
        [SerializeField] GameObject failPanel;
        [SerializeField] TMP_Text failMessage;
        [SerializeField] FrameAnimation completePenguin;
        [SerializeField] FrameAnimation failPenguin;
        [Tooltip("Spoken when the Oops dialog opens.")]
        [SerializeField] AudioClip oopsClip;

        Camera cam;
        Coroutine comboRoutine;

        void Awake()
        {
            cam = Camera.main;
            plusOneTemplate.gameObject.SetActive(false);
            comboBubble.gameObject.SetActive(false);
            pausePanel.SetActive(false);
            completePanel.SetActive(false);
            if (failPanel != null) failPanel.SetActive(false);
        }

        public void Setup(int level, int points)
        {
            levelText.text = "LEVEL " + level;
            SetPoints(points);
            SetSound(AudioListener.volume > 0f);
        }

        public void SetPoints(int points) => pointsText.text = points.ToString();

        public void SetSound(bool on)
        {
            var c = soundButton.color;
            c.a = on ? 1f : 0.5f;
            soundButton.color = c;
        }

        Vector2 ToFx(Vector3 world)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(fxLayer, cam.WorldToScreenPoint(world), null, out var local);
            return local;
        }

        public void ShowPlusOne(Vector3 world) => StartCoroutine(PlusOne(ToFx(world)));

        IEnumerator PlusOne(Vector2 at)
        {
            var rt = Instantiate(plusOneTemplate, fxLayer);
            rt.gameObject.SetActive(true);
            var group = rt.GetComponent<CanvasGroup>();
            const float duration = 0.8f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                rt.anchoredPosition = at + new Vector2(0f, 40f + 140f * k);
                rt.localScale = Vector3.one * (k < 0.2f ? Mathf.Lerp(0.4f, 1.1f, k / 0.2f) : 1f);
                group.alpha = k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f;
                yield return null;
            }
            Destroy(rt.gameObject);
        }

        public void ShowCombo(int combo, Vector3 world)
        {
            comboText.text = "Combo\n<size=130%>x" + combo + "</size>";
            if (comboRoutine != null) StopCoroutine(comboRoutine);
            comboRoutine = StartCoroutine(Combo(ToFx(world)));
        }

        IEnumerator Combo(Vector2 at)
        {
            comboBubble.gameObject.SetActive(true);
            comboBubble.anchoredPosition = at;
            var group = comboBubble.GetComponent<CanvasGroup>();
            const float duration = 1.1f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                comboBubble.localScale = Vector3.one * (k < 0.15f ? EaseOutBack(k / 0.15f) : 1f);
                group.alpha = k < 0.75f ? 1f : 1f - (k - 0.75f) / 0.25f;
                yield return null;
            }
            comboBubble.gameObject.SetActive(false);
        }

        public void ShowPause(bool show)
        {
            pausePanel.SetActive(show);
            if (show) StartCoroutine(PopIn(pausePanel.transform.GetChild(1)));
        }

        public void ShowComplete(int stars, string word)
        {
            completeWord.text = word;
            completePanel.SetActive(true);
            StartCoroutine(PopIn(completePanel.transform.GetChild(1)));
            StartCoroutine(Stars(stars));
            if (completePenguin != null) completePenguin.Play();
        }

        public void ShowFail(string caught, string target)
        {
            failMessage.text = "That was <color=#E8543F>" + caught + "</color>.\nCatch " + target + "!";
            failPanel.SetActive(true);
            StartCoroutine(PopIn(failPanel.transform.GetChild(1)));
            if (oopsClip != null) UiSound.Play(oopsClip, 1f);
            if (failPenguin != null) failPenguin.Play();
        }

        IEnumerator Stars(int earned)
        {
            foreach (var s in completeStars) { s.color = starOff; s.transform.localScale = Vector3.one; }
            yield return new WaitForSecondsRealtime(0.35f);
            for (int i = 0; i < completeStars.Length && i < earned; i++)
            {
                completeStars[i].color = Color.white;
                yield return PopIn(completeStars[i].transform);
            }
        }

        static IEnumerator PopIn(Transform target)
        {
            const float duration = 0.35f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                target.localScale = Vector3.one * EaseOutBack(t / duration);
                yield return null;
            }
            target.localScale = Vector3.one;
        }

        static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }
    }
}

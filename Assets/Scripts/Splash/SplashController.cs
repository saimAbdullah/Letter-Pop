using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>
    /// Splash: logo pop-in, penguin idle bob, loading bar, then switches to Home.
    /// Also used as the short loading screen between screens, see <see cref="LoadVia"/>.
    /// </summary>
    public class SplashController : MonoBehaviour
    {
        [SerializeField] string nextScene = "Home";

        [Header("Logo pop-in")]
        [SerializeField] RectTransform logo;
        [SerializeField] float logoPopDuration = 0.6f;

        [Header("Penguin idle bob")]
        [SerializeField] RectTransform penguin;
        [SerializeField] float bobHeight = 18f;
        [SerializeField] float bobPeriod = 2.4f;

        [Header("Loading bar")]
        [SerializeField] Image barFill;
        [SerializeField] float minDuration = 3.5f;
        [SerializeField] float fillSpeed = 1.5f;

        [Header("Cloud save")]
        [Tooltip("At app start the bar stops short of full until the cloud progress has been fetched.")]
        [SerializeField, Range(0f, 1f)] float cloudHoldAt = 0.9f;
        [Tooltip("Never wait longer than this for the cloud (no internet etc.); the game then uses the phone's save.")]
        [SerializeField] float cloudTimeout = 12f;
        bool waitForCloud;

        // Set by LoadVia: the scene to open after a short loading screen (null = normal app start).
        static string pendingScene;
        static float pendingDuration;

        /// <summary>Shows this loading screen for about <paramref name="duration"/> seconds, then opens <paramref name="scene"/>.</summary>
        public static void LoadVia(string splashScene, string scene, float duration)
        {
            pendingScene = scene;
            pendingDuration = duration;
            SceneLoader.Load(splashScene);
        }

        AsyncOperation loadOp;
        Vector2 penguinBasePos;
        float startTime;
        float shownFill;
        bool leaving;

        void Awake()
        {
            if (logo != null) logo.localScale = Vector3.zero;
            if (penguin != null) penguinBasePos = penguin.anchoredPosition;
            if (barFill != null) barFill.fillAmount = 0f;
        }

        void Start()
        {
            startTime = Time.time;
            if (pendingScene != null)
            {
                nextScene = pendingScene;
                minDuration = pendingDuration;
                fillSpeed = Mathf.Max(fillSpeed, 1.5f / pendingDuration);
                pendingScene = null;
            }
            else
            {
                // App start: fetch the player's progress from Google Play / iCloud before opening the game.
                waitForCloud = true;
                CloudSave.StartFetch();
            }
            loadOp = SceneLoader.Preload(nextScene);
            if (logo != null) StartCoroutine(PopIn(logo, logoPopDuration));
        }

        void Update()
        {
            float elapsed = Time.time - startTime;

            if (penguin != null)
            {
                float bob = Mathf.Sin(elapsed * 2f * Mathf.PI / bobPeriod) * bobHeight;
                penguin.anchoredPosition = penguinBasePos + new Vector2(0f, bob);
            }

            // The bar never runs ahead of the minimum time or of the real loading progress.
            float target = Mathf.Min(elapsed / minDuration, SceneLoader.Progress(loadOp));
            if (waitForCloud)
            {
                CloudSave.Tick();
                if (CloudSave.FetchDone || elapsed > cloudTimeout) waitForCloud = false;
                else target = Mathf.Min(target, cloudHoldAt);
            }
            shownFill = Mathf.MoveTowards(shownFill, target, fillSpeed * Time.deltaTime);
            if (barFill != null) barFill.fillAmount = shownFill;

            if (!leaving && !waitForCloud && shownFill >= 1f && SceneLoader.IsReady(loadOp))
            {
                leaving = true;
                SceneLoader.Activate(loadOp);
            }
        }

        static IEnumerator PopIn(RectTransform target, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float s = EaseOutBack(Mathf.Clamp01(t / duration));
                target.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            target.localScale = Vector3.one;
        }

        // Scale 0 -> ~1.1 -> 1 (slight overshoot).
        static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float p = x - 1f;
            return 1f + c3 * p * p * p + c1 * p * p;
        }
    }
}

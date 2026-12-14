using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>Home screen: staggered pop-in of the menu, category cards and bottom buttons.</summary>
    public class HomeController : MonoBehaviour
    {
        [Header("Pop-in (in order)")]
        [SerializeField] RectTransform[] popInItems;
        [SerializeField] float popDuration = 0.45f;
        [SerializeField] float popStagger = 0.07f;

        [Header("Scenes")]
        [SerializeField] string levelSelectScene = "LevelSelect";

        [Header("Category tap")]
        [SerializeField] AudioClip tapClip;
        [SerializeField] CardShine alphabetsCard;
        [SerializeField] CardShine familiesCard;
        [SerializeField] CardShine numbersCard;
        [SerializeField] CardShine mathCard;
        [Tooltip("Time the card shines before the level screen opens.")]
        [SerializeField] float openDelay = 0.45f;

        [Header("Sound button")]
        [SerializeField] Image soundButtonImage;

        bool soundOn = true;
        bool opening;

        void Awake()
        {
            // Sound can be muted from the Game screen too, so start from the shared state.
            soundOn = AudioListener.volume > 0f;
            if (soundButtonImage != null)
                soundButtonImage.color = soundOn ? Color.white : new Color(1f, 1f, 1f, 0.5f);
            foreach (var item in popInItems)
                if (item != null) item.localScale = Vector3.zero;
        }

        void Start()
        {
            for (int i = 0; i < popInItems.Length; i++)
                if (popInItems[i] != null) StartCoroutine(PopIn(popInItems[i], i * popStagger));
        }

        // Each category card opens its level select.
        public void OnAlphabetsPressed() => StartGame(GameMode.Alphabets, alphabetsCard);
        public void OnFamiliesPressed() => StartGame(GameMode.Families, familiesCard);
        public void OnNumbersPressed() => StartGame(GameMode.Numbers, numbersCard);
        public void OnMathPressed() => StartGame(GameMode.MathLevels, mathCard);

        void StartGame(GameMode mode, CardShine card)
        {
            if (opening) return;
            opening = true;
            GameController.RequestedMode = mode;
            UiSound.Play(tapClip);
            if (card != null) card.Play();
            StartCoroutine(OpenAfter(openDelay));
        }

        IEnumerator OpenAfter(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            SceneLoader.Load(levelSelectScene);
        }

        // These modes are not built yet; the handlers are the hook-up points.
        public void OnSettingsPressed() => Debug.Log("[Home] Settings: coming next");

        public void OnSoundPressed()
        {
            soundOn = !soundOn;
            AudioListener.volume = soundOn ? 1f : 0f;
            if (soundButtonImage != null)
                soundButtonImage.color = soundOn ? Color.white : new Color(1f, 1f, 1f, 0.5f);
        }

        IEnumerator PopIn(RectTransform target, float delay)
        {
            yield return new WaitForSeconds(delay);
            float t = 0f;
            while (t < popDuration)
            {
                t += Time.deltaTime;
                float s = EaseOutBack(Mathf.Clamp01(t / popDuration));
                target.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            target.localScale = Vector3.one;
        }

        static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float p = x - 1f;
            return 1f + c3 * p * p * p + c1 * p * p;
        }
    }
}

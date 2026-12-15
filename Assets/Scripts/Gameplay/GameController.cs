using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LetterPop
{
    /// <summary>
    /// One target per level. Alphabets: catch the letter ("A for Apple"). Families: the capital is shown, catch its small letter (A → a).
    /// Numbers: the number flies in and parks in the header, then catch it (levels 1–50).
    /// Math: a sum ("2 + 3 = ?") flies in and parks in the header, then catch its answer (levels 1–50).
    /// Catching the right one once completes the level; catching anything else fails it.
    /// </summary>
    public class GameController : MonoBehaviour
    {
        /// <summary>Set by the level select screen before loading this scene. 0 = use <see cref="testLevel"/>.</summary>
        public static int RequestedLevel;
        /// <summary>Set by Home before loading this scene; kept across Next/Replay.</summary>
        public static GameMode RequestedMode;

        [SerializeField] int testLevel = 1;
        [SerializeField] BubbleSpawner spawner;
        [SerializeField] PenguinController penguin;
        [SerializeField] WordBar wordBar;
        [SerializeField] GameHud hud;
        [SerializeField] SpellingReveal spelling;
        [SerializeField] NumberIntro numberIntro;
        [SerializeField] TargetHint hint;
        [SerializeField] float completeDelay = 1.3f;
        [SerializeField] float failDelay = 0.8f;
        [Tooltip("Where the Home buttons in the game go back to.")]
        [UnityEngine.Serialization.FormerlySerializedAs("homeScene")]
        [SerializeField] string levelSelectScene = "LevelSelect";

        [Header("Audio hooks (optional)")]
        [SerializeField] AudioSource sfx;
        [SerializeField] AudioClip catchClip;
        [SerializeField] AudioClip wrongClip;
        [SerializeField] AudioClip completeClip;

        int level, points;
        LevelInfo info;
        MathQuestion question;

        /// <summary>Math sums always use one bold unicorn magenta, so they stand out on the rainbow.</summary>
        static readonly Color MathColor = new Color32(0xE0, 0x2F, 0xA8, 255);

        /// <summary>Colour of the big header text: Math keeps its unicorn colour, other modes follow the target.</summary>
        Color HeaderColor => Mode == GameMode.MathLevels ? MathColor : LevelDatabase.PlaceholderColor(Word);
        bool finished;

        public int Level => level;
        public GameMode Mode { get; private set; }
        /// <summary>The object word shown with the letter, e.g. "Apple".</summary>
        public string Word { get; private set; }
        /// <summary>The only letter/number that may be caught this level.</summary>
        public string Needed { get; private set; }
        public int LevelCount => LevelDatabase.LevelCount(Mode);
        public bool Finished => finished;
        public bool Failed { get; private set; }

        void Start()
        {
            Time.timeScale = 1f;
            Mode = RequestedMode;
            level = Mathf.Clamp(RequestedLevel > 0 ? RequestedLevel : testLevel, 1, Mathf.Max(1, LevelCount));
            RequestedLevel = 0;
            points = PlayerPrefs.GetInt(LevelDatabase.PointsKey, 0);
            hud.Setup(level, points);
            spawner.Caught += OnCaught;

            var choices = new List<string>();
            if (Mode == GameMode.MathLevels)
            {
                // One sum per level, a new one each time it's played; the wrong answers fall as the other bubbles.
                var definition = MathLevelDatabase.Get(level);
                question = MathQuestionGenerator.Generate(definition, Random.Range(0, int.MaxValue))[0];
                Needed = Word = question.Answer.ToString();
                foreach (int wrong in question.Distractors) choices.Add(wrong.ToString());
                choices.Add(Needed);
                wordBar.ShowPictureOnly(null, MathColor, question.Text);
                spawner.HighlightNeeded = false;
                spawner.Configure(definition.fallSpeedMultiplier, definition.bubblesOnScreen);
                StartCoroutine(MathStart(choices));
                return;
            }
            if (Mode == GameMode.Numbers)
            {
                Needed = Word = level.ToString();
                // Single-digit levels only drop single digits (1–9); from 10 on, any number up to 50 can fall.
                int highest = level <= 9 ? 9 : LevelDatabase.NumberCount;
                for (int n = 1; n <= highest; n++) choices.Add(n.ToString());
                wordBar.ShowPictureOnly(null, LevelDatabase.PlaceholderColor(Word), Needed);
                spawner.HighlightNeeded = false;
                StartCoroutine(NumbersStart(choices));
                return;
            }

            info = LevelDatabase.Get(level);
            Word = info.word;
            char capital = char.ToUpperInvariant(info.letter[0]);
            bool small = Mode == GameMode.Families;
            Needed = (small ? char.ToLowerInvariant(capital) : capital).ToString();
            for (char c = 'A'; c <= 'Z'; c++) choices.Add((small ? char.ToLowerInvariant(c) : c).ToString());

            // Families shows only the capital letter; Alphabets shows the object picture.
            var picture = small ? null : LevelDatabase.LoadSprite(info);
            wordBar.ShowPictureOnly(picture, LevelDatabase.PlaceholderColor(Word), capital.ToString());
            spawner.HighlightNeeded = !small;
            if (numberIntro != null && (small || picture != null))
            {
                // The target shows big in the middle first, then flies to the header:
                // Alphabets = the object, Families = the capital letter (both silent: "A for Apple" is spoken at level complete).
                var intro = small
                    ? numberIntro.Play(capital.ToString(), LevelDatabase.PlaceholderColor(Word), null, wordBar.Icon)
                    : numberIntro.Play(Needed, Color.white, picture, null, wordBar.Icon); // "A for Apple" is spoken only at level complete
                StartCoroutine(StartAfterIntro(intro, choices));
                return;
            }
            spawner.Begin(level, LevelCount, choices, Needed, Needed);
            spawner.SetNeeded(Needed);
            ShowHint();
        }

        IEnumerator NumbersStart(List<string> choices)
        {
            var intro = numberIntro != null
                ? numberIntro.Play(Needed, LevelDatabase.PlaceholderColor(Word), LevelDatabase.LoadNumberVoice(level), wordBar.Icon)
                : null;
            return StartAfterIntro(intro, choices);
        }

        IEnumerator MathStart(List<string> choices)
        {
            var intro = numberIntro != null
                ? numberIntro.Play(question.Text, MathColor, null, wordBar.Icon)
                : null;
            return StartAfterIntro(intro, choices);
        }

        IEnumerator StartAfterIntro(IEnumerator intro, List<string> choices)
        {
            if (intro != null) yield return intro;
            if (finished) yield break;
            ShowHint();
            // Early levels keep look-alike letters/numbers away; sums use their own nearby wrong answers.
            spawner.Begin(level, LevelCount, choices, Needed, Mode == GameMode.MathLevels ? "" : Needed);
            spawner.SetNeeded(Needed);
        }

        void OnDestroy()
        {
            if (spawner != null) spawner.Caught -= OnCaught;
        }

        void OnCaught(LetterBubble bubble)
        {
            if (finished) { bubble.Pop(false); return; }

            if (bubble.Letter == Needed)
            {
                bubble.Pop(true);
                points++;
                hud.SetPoints(points);
                hud.ShowPlusOne(bubble.transform.position);
                Play(catchClip);
                StartCoroutine(Complete());
            }
            else
            {
                bubble.Pop(false);
                Play(wrongClip);
                StartCoroutine(Fail(bubble.Letter));
            }
        }

        /// <summary>"Catch the letter B" under the header picture, once per level.</summary>
        void ShowHint()
        {
            if (hint == null) return;
            if (Mode == GameMode.MathLevels)
            {
                // Never show the answer: just the task, then nothing.
                hint.Show("Catch the answer!", null);
                return;
            }
            string target = "<color=#" + ColorUtility.ToHtmlStringRGB(LevelDatabase.PlaceholderColor(Word)) + ">" + Needed + "</color>";
            string what = Mode == GameMode.Numbers ? "the number " : Mode == GameMode.Families ? "the small letter " : "the letter ";
            // Alphabets keeps just the target letter on screen afterwards; Families and Numbers show nothing after the hint.
            hint.Show("Catch " + what + target, Mode == GameMode.Alphabets ? target : null);
        }

        IEnumerator Complete()
        {
            finished = true;
            // Alphabets: the target letter in the hint flies to the centre. Families/Numbers: the big header letter does.
            bool fly = false;
            Vector3 flyFrom = default;
            float flyHeight = 0f;
            TMPro.TMP_Text header = Mode == GameMode.Alphabets ? null : wordBar.IconLetter;
            // Math: the header sum shows its answer ("2 + 3 = 5") before it flies to the centre.
            string solved = question != null ? question.Text.Replace("?", Needed) : null;
            if (Mode == GameMode.MathLevels) header.text = solved;
            if (Mode == GameMode.Alphabets) fly = hint != null && hint.TryGetTarget(out flyFrom, out flyHeight);
            else
            {
                fly = TextBounds.TryGet(header, false, out flyFrom, out flyHeight);
                if (hint != null) hint.Hide();
            }
            spawner.Stop();
            penguin.InputEnabled = false;
            if (!fly || Mode == GameMode.Alphabets) wordBar.Celebrate();
            Play(completeClip);

            // 1st try = 3 stars, 2nd try = 2, after that 1. The try count starts over once the level is done.
            string failsKey = LevelDatabase.FailsKey(Mode, level);
            int stars = Mathf.Clamp(3 - PlayerPrefs.GetInt(failsKey, 0), 1, 3);
            PlayerPrefs.DeleteKey(failsKey);
            string key = LevelDatabase.StarsKey(Mode, level);
            if (stars > PlayerPrefs.GetInt(key, 0)) PlayerPrefs.SetInt(key, stars);
            PlayerPrefs.SetInt(LevelDatabase.PointsKey, points);
            PlayerPrefs.Save();
            CloudSave.Upload();

            if (fly && numberIntro != null)
            {
                yield return new WaitForSeconds(0.25f);
                if (hint != null) hint.Hide();
                if (Mode == GameMode.Alphabets)
                    yield return numberIntro.ShowCaught(Needed, LevelDatabase.PlaceholderColor(Word), flyFrom, flyHeight);
                else
                {
                    // The header letter leaves its place while it flies, and is back when it's done.
                    header.enabled = false;
                    yield return numberIntro.ShowCaught(header.text, HeaderColor, flyFrom, flyHeight);
                    header.enabled = true;
                }
            }
            else yield return new WaitForSeconds(completeDelay);
            if (Mode == GameMode.Numbers)
            {
                hud.ShowComplete(stars, Needed);
                yield break;
            }
            if (Mode == GameMode.MathLevels)
            {
                hud.ShowComplete(stars, solved);
                yield break;
            }
            if (Mode == GameMode.Families)
            {
                hud.ShowComplete(stars, Needed.ToUpperInvariant() + " " + Needed);
                yield break;
            }
            if (spelling != null)
                yield return spelling.Play(Word, Needed[0], LevelDatabase.LoadSprite(info), LevelDatabase.LoadVoice(info));
            hud.ShowComplete(stars, Needed + " for " + Word);
        }

        IEnumerator Fail(string caught)
        {
            finished = true;
            Failed = true;
            if (hint != null) hint.Hide();
            string failsKey = LevelDatabase.FailsKey(Mode, level);
            PlayerPrefs.SetInt(failsKey, PlayerPrefs.GetInt(failsKey, 0) + 1);
            PlayerPrefs.Save();
            spawner.Stop();
            penguin.ShowSad();

            yield return new WaitForSeconds(failDelay);
            string target = "<color=#3FA34D>" + Needed + "</color>";
            hud.ShowFail(caught, Mode == GameMode.Families ? "small " + target
                : Mode == GameMode.Numbers || Mode == GameMode.MathLevels ? target : target + " for " + Word);
        }

        void Play(AudioClip clip)
        {
            if (sfx != null && clip != null) sfx.PlayOneShot(clip);
        }

        // ---- Buttons ----

        public void Pause()
        {
            if (finished) return;
            Time.timeScale = 0f;
            penguin.InputEnabled = false;
            hud.ShowPause(true);
        }

        public void Resume()
        {
            hud.ShowPause(false);
            penguin.InputEnabled = true;
            Time.timeScale = 1f;
        }

        public void Restart() => LoadLevel(level);

        public void NextLevel() => LoadLevel(level % Mathf.Max(1, LevelCount) + 1);

        public void Home()
        {
            Time.timeScale = 1f;
            SceneLoader.Load(levelSelectScene);
        }

        public void ToggleSound()
        {
            bool on = AudioListener.volume <= 0f;
            AudioListener.volume = on ? 1f : 0f;
            hud.SetSound(on);
        }

        void LoadLevel(int number)
        {
            Time.timeScale = 1f;
            RequestedLevel = number;
            SceneLoader.Load(SceneManager.GetActiveScene().name);
        }
    }
}

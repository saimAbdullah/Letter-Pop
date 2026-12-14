using UnityEngine;

namespace LetterPop
{
    /// <summary>Loads level data from Resources/levels.json and object pictures from Resources/Objects.</summary>
    public static class LevelDatabase
    {
        static LevelInfo[] levels;

        // Domain reload may be off in the editor, so drop the cache each time play starts.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCache() => levels = null;

        public static LevelInfo[] All
        {
            get
            {
                if (levels == null)
                {
                    var json = Resources.Load<TextAsset>("levels");
                    levels = json != null ? JsonUtility.FromJson<LevelList>(json.text).levels : new LevelInfo[0];
                }
                return levels;
            }
        }

        public static int Count => All.Length;

        /// <summary>Level numbers start at 1.</summary>
        public static LevelInfo Get(int level) => All[Mathf.Clamp(level - 1, 0, Count - 1)];

        /// <summary>The object picture, or null when the file is not there yet (show a placeholder).</summary>
        public static Sprite LoadSprite(LevelInfo info) => Resources.Load<Sprite>("Objects/" + info.sprite);

        /// <summary>Optional voice line ("A for Apple") from Resources/Voice, named like the sprite. Null when not recorded yet.</summary>
        public static AudioClip LoadVoice(LevelInfo info) => Resources.Load<AudioClip>("Voice/" + info.sprite);

        /// <summary>A stable logo colour per letter or number (A, B, C… / 1, 2, 3… each get the next colour).</summary>
        public static Color PlaceholderColor(string word)
        {
            if (string.IsNullOrEmpty(word)) return LogoLetter.ColorAt(0);
            if (int.TryParse(word, out int n)) return LogoLetter.ColorAt(n - 1);
            return LogoLetter.ColorAt(char.ToUpperInvariant(word[0]) - 'A');
        }

        /// <summary>Numbers mode: levels 1–50, one number each.</summary>
        public const int NumberCount = 50;

        /// <summary>How many levels a Home category has.</summary>
        public static int LevelCount(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Numbers: return NumberCount;
                case GameMode.MathLevels: return MathLevelDatabase.LevelCount;
                default: return Count;
            }
        }

        /// <summary>Spoken number for Numbers mode (Resources/Numbers/12), or null.</summary>
        public static AudioClip LoadNumberVoice(int number) => Resources.Load<AudioClip>("Numbers/" + number);

        /// <summary>How many times this level was failed since it was last completed.</summary>
        public static string FailsKey(GameMode mode, int level) => "LetterPop." + mode + ".Fails." + level;

        public static string StarsKey(GameMode mode, int level) => "LetterPop." + mode + ".Stars." + level;
        public const string PointsKey = "LetterPop.Points";
    }
}

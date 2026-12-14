using UnityEngine;

namespace LetterPop
{
    /// <summary>The 50 Math levels (1–30 easy, 31–50 a little harder) from Resources/Levels/math_levels.json, loaded once.</summary>
    public static class MathLevelDatabase
    {
        /// <summary>Number of Math levels (the JSON must have exactly this many; a test checks it).</summary>
        public const int LevelCount = 50;

        static MathLevelDefinition[] levels;

        public static MathLevelDefinition[] All
        {
            get
            {
                if (levels == null)
                {
                    var json = Resources.Load<TextAsset>("Levels/math_levels");
                    levels = json != null ? JsonUtility.FromJson<MathLevelList>(json.text).levels : new MathLevelDefinition[0];
                }
                return levels;
            }
        }

        /// <summary>Level numbers start at 1.</summary>
        public static MathLevelDefinition Get(int level) => All[Mathf.Clamp(level - 1, 0, All.Length - 1)];
    }
}

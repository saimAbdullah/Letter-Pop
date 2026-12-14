namespace LetterPop
{
    /// <summary>Which Home category started the Game scene.</summary>
    public enum GameMode
    {
        /// <summary>Catch the level's letter, e.g. A for Apple.</summary>
        Alphabets,
        /// <summary>Capital letter is shown, catch its small letter (A → a).</summary>
        Families,
        /// <summary>A number (1–50) flies in, parks in the header, then catch it.</summary>
        Numbers,
        /// <summary>Simple sums (+ − × ÷), 50 levels from Resources/Levels/math_levels.json. Shown as "MATH".</summary>
        MathLevels,
    }
}

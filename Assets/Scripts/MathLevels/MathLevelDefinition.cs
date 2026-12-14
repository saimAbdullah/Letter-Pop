using System;

namespace LetterPop
{
    /// <summary>
    /// One Math level, as stored in Resources/Levels/math_levels.json. Only the ranges of the listed
    /// <see cref="operations"/> are used ("add", "subtract", "multiply", "divide"). No UnityEngine types, so it can be tested as plain C#.
    /// </summary>
    [Serializable]
    public class MathLevelDefinition
    {
        public int level;
        public string[] operations;

        // Addition: both numbers are at least 1 and the sum is at most this.
        public int addMaxSum;
        // Addition: the sum is at least this (0 = no minimum). Keeps the harder levels from asking 1 + 1.
        public int addMinSum;

        // Subtraction: the first number is at most this, the result at least subMinResult.
        public int subMaxMinuend;
        public int subMinResult;
        // Subtraction: the first number is at least this (0 = no minimum).
        public int subMinMinuend;

        // Multiplication: one of these tables times a factor in [mulFactorMin, mulFactorMax].
        public int[] mulTables;
        public int mulFactorMin;
        public int mulFactorMax;

        // Division: exact only. One of these divisors, the answer in [divQuotientMin, divQuotientMax].
        public int[] divDivisors;
        public int divQuotientMin;
        public int divQuotientMax;

        public int questionCount = 5;
        public int lives = 3;
        public float fallSpeedMultiplier = 1f;
        public int bubblesOnScreen = 3;
        public bool showPictureHint;
    }

    /// <summary>The JSON root: { "levels": [ ... ] }.</summary>
    [Serializable]
    public class MathLevelList
    {
        public MathLevelDefinition[] levels;
    }
}

using System;
using System.Collections.Generic;

namespace LetterPop
{
    /// <summary>
    /// Makes the questions of a Math level. Plain C# (no UnityEngine), and deterministic:
    /// the same level and seed always give the same questions.
    /// </summary>
    public static class MathQuestionGenerator
    {
        public const string Add = "add", Subtract = "subtract", Multiply = "multiply", Divide = "divide";
        public const int DistractorCount = 3;
        /// <summary>Wrong answers are at most this far from the right one.</summary>
        public const int DistractorSpread = 4;

        /// <summary>
        /// <paramref name="definition"/>.questionCount different questions (fewer only if the level's ranges allow fewer).
        /// With several operations they take turns, so a mixed level shows a bit of everything.
        /// </summary>
        public static List<MathQuestion> Generate(MathLevelDefinition definition, int seed)
        {
            var rng = new Rng(unchecked(seed * 7919 + definition.level * 104729 + 17));

            // Every possible question per operation, shuffled.
            var pools = new List<List<MathQuestion>>();
            foreach (string op in definition.operations ?? new string[0])
            {
                var pool = AllQuestions(definition, op, rng);
                Shuffle(pool, rng);
                if (pool.Count > 0) pools.Add(pool);
            }
            Shuffle(pools, rng);

            var result = new List<MathQuestion>();
            var seen = new HashSet<string>();
            for (int round = 0; result.Count < definition.questionCount; round++)
            {
                bool any = false;
                foreach (var pool in pools)
                {
                    if (round >= pool.Count) continue;
                    any = true;
                    var q = pool[round];
                    if (seen.Add(q.Text)) result.Add(q);
                    if (result.Count == definition.questionCount) break;
                }
                if (!any) break;
            }
            return result;
        }

        static List<MathQuestion> AllQuestions(MathLevelDefinition d, string op, Rng rng)
        {
            var list = new List<MathQuestion>();
            switch (op)
            {
                case Add:
                    for (int a = 1; a < d.addMaxSum; a++)
                        for (int b = 1; a + b <= d.addMaxSum; b++)
                            if (a + b >= d.addMinSum) list.Add(Make(op, a, b, a + " + " + b, a + b, rng));
                    break;
                case Subtract:
                    for (int a = Math.Max(1, d.subMinMinuend); a <= d.subMaxMinuend; a++)
                        for (int b = 1; a - b >= Math.Max(0, d.subMinResult); b++)
                            list.Add(Make(op, a, b, a + " - " + b, a - b, rng));
                    break;
                case Multiply:
                    foreach (int t in d.mulTables ?? new int[0])
                        for (int f = d.mulFactorMin; f <= d.mulFactorMax; f++)
                            list.Add(Make(op, t, f, t + " x " + f, t * f, rng));
                    break;
                case Divide:
                    foreach (int v in d.divDivisors ?? new int[0])
                    {
                        if (v <= 0) continue;
                        for (int q = d.divQuotientMin; q <= d.divQuotientMax; q++)
                            list.Add(Make(op, v * q, v, v * q + " ÷ " + v, q, rng)); // exact by construction
                    }
                    break;
            }
            // The same text can come from two tables (e.g. tables 2 and 5 never clash, but keep it safe).
            var unique = new List<MathQuestion>();
            var texts = new HashSet<string>();
            foreach (var q in list) if (texts.Add(q.Text)) unique.Add(q);
            return unique;
        }

        static MathQuestion Make(string op, int left, int right, string sum, int answer, Rng rng) =>
            new MathQuestion(op, left, right, sum + " = ?", answer, Distractors(answer, rng));

        /// <summary>Three different wrong answers, 1 to 4 away from the answer, never negative.</summary>
        public static int[] Distractors(int answer, Rng rng)
        {
            var options = new List<int>();
            for (int d = -DistractorSpread; d <= DistractorSpread; d++)
                if (d != 0 && answer + d >= 0) options.Add(answer + d);
            Shuffle(options, rng);
            var picked = new int[DistractorCount];
            for (int i = 0; i < DistractorCount; i++) picked[i] = options[i];
            return picked;
        }

        static void Shuffle<T>(IList<T> list, Rng rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                T tmp = list[i]; list[i] = list[j]; list[j] = tmp;
            }
        }

        /// <summary>Small fixed random generator (xorshift), so results never depend on the .NET/Mono version.</summary>
        public class Rng
        {
            uint state;

            public Rng(int seed) { state = (uint)seed ^ 0x9E3779B9u; if (state == 0) state = 1; }

            /// <summary>0 ≤ result &lt; max.</summary>
            public int Next(int max)
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                return (int)(state % (uint)max);
            }
        }
    }
}

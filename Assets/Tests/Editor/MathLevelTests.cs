using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace LetterPop.Tests
{
    /// <summary>Checks the 50 Math levels (1–30 easy, 31–50 a little harder) and the questions they generate.</summary>
    public class MathLevelTests
    {
        static readonly int[] Seeds = { 0, 1, 7, 42, 12345 };

        static IEnumerable<(MathLevelDefinition level, int seed, List<MathQuestion> questions)> AllLevels()
        {
            foreach (var d in MathLevelDatabase.All)
                foreach (int seed in Seeds)
                    yield return (d, seed, MathQuestionGenerator.Generate(d, seed));
        }

        [Test]
        public void LevelCountIs50()
        {
            Assert.AreEqual(50, MathLevelDatabase.LevelCount);
            Assert.AreEqual(50, MathLevelDatabase.All.Length);
            for (int i = 0; i < 50; i++) Assert.AreEqual(i + 1, MathLevelDatabase.All[i].level);
            Assert.AreEqual(50, LevelDatabase.LevelCount(GameMode.MathLevels));
        }

        [Test]
        public void EveryLevelGivesFiveValidQuestions()
        {
            foreach (var (d, seed, qs) in AllLevels())
            {
                Assert.AreEqual(5, d.questionCount, "level " + d.level);
                Assert.AreEqual(5, qs.Count, "level " + d.level + " seed " + seed);
                foreach (var q in qs)
                {
                    StringAssert.EndsWith(" = ?", q.Text);
                    Assert.IsTrue(d.operations.Contains(q.Operation), "level " + d.level + ": " + q.Text);
                    Assert.AreEqual(Solve(q), q.Answer, q.Text);
                }
            }
        }

        [Test]
        public void NoNegativeAnswers()
        {
            foreach (var (d, _, qs) in AllLevels())
                foreach (var q in qs)
                {
                    Assert.GreaterOrEqual(q.Answer, 0, "level " + d.level + ": " + q.Text);
                    Assert.GreaterOrEqual(q.Left, 0, q.Text);
                    Assert.GreaterOrEqual(q.Right, 0, q.Text);
                }
        }

        [Test]
        public void DivisionIsAlwaysExact()
        {
            int checkedCount = 0;
            foreach (var (d, _, qs) in AllLevels())
                foreach (var q in qs.Where(q => q.Operation == MathQuestionGenerator.Divide))
                {
                    Assert.Greater(q.Right, 0, q.Text);
                    Assert.AreEqual(0, q.Left % q.Right, "remainder in " + q.Text);
                    Assert.AreEqual(q.Left / q.Right, q.Answer, q.Text);
                    checkedCount++;
                }
            Assert.Greater(checkedCount, 0, "no division questions were generated");
        }

        [Test]
        public void DistractorsAreUniqueCloseAndNotTheAnswer()
        {
            foreach (var (d, _, qs) in AllLevels())
                foreach (var q in qs)
                {
                    Assert.AreEqual(3, q.Distractors.Length, q.Text);
                    Assert.AreEqual(3, q.Distractors.Distinct().Count(), "duplicate distractor in " + q.Text);
                    foreach (int x in q.Distractors)
                    {
                        Assert.AreNotEqual(q.Answer, x, q.Text);
                        Assert.GreaterOrEqual(x, 0, q.Text);
                        int gap = System.Math.Abs(x - q.Answer);
                        Assert.That(gap, Is.InRange(1, 4), q.Text + " distractor " + x);
                    }
                }
        }

        [Test]
        public void NoDuplicateQuestionsWithinALevel()
        {
            foreach (var (d, seed, qs) in AllLevels())
                Assert.AreEqual(qs.Count, qs.Select(q => q.Text).Distinct().Count(), "level " + d.level + " seed " + seed);
        }

        [Test]
        public void QuestionsStayInsideTheLevelRanges()
        {
            foreach (var (d, _, qs) in AllLevels())
                foreach (var q in qs)
                {
                    switch (q.Operation)
                    {
                        case MathQuestionGenerator.Add:
                            Assert.LessOrEqual(q.Answer, d.addMaxSum, q.Text);
                            Assert.GreaterOrEqual(q.Answer, d.addMinSum, q.Text); break;
                        case MathQuestionGenerator.Subtract:
                            Assert.LessOrEqual(q.Left, d.subMaxMinuend, q.Text);
                            Assert.GreaterOrEqual(q.Left, d.subMinMinuend, q.Text);
                            Assert.GreaterOrEqual(q.Answer, 1, q.Text); break;
                        case MathQuestionGenerator.Multiply:
                            CollectionAssert.Contains(d.mulTables, q.Left, q.Text);
                            Assert.That(q.Right, Is.InRange(d.mulFactorMin, d.mulFactorMax), q.Text); break;
                        case MathQuestionGenerator.Divide:
                            CollectionAssert.Contains(d.divDivisors, q.Right, q.Text);
                            Assert.That(q.Answer, Is.InRange(d.divQuotientMin, d.divQuotientMax), q.Text); break;
                    }
                }
        }

        [Test]
        public void SameLevelAndSeedGiveTheSameQuestions()
        {
            foreach (var d in MathLevelDatabase.All)
            {
                var a = MathQuestionGenerator.Generate(d, 99).Select(q => q.Text + "|" + string.Join(",", q.Distractors));
                var b = MathQuestionGenerator.Generate(d, 99).Select(q => q.Text + "|" + string.Join(",", q.Distractors));
                CollectionAssert.AreEqual(a.ToList(), b.ToList(), "level " + d.level);
            }
        }

        [Test]
        public void LevelSettingsFollowTheProgression()
        {
            foreach (var d in MathLevelDatabase.All)
            {
                Assert.AreEqual(3, d.lives, "level " + d.level);
                float speed = d.level <= 30 ? 1f + 0.8f * (d.level - 1) / 29f : 1.8f + 0.4f * (d.level - 30) / 20f;
                Assert.AreEqual(speed, d.fallSpeedMultiplier, 0.001f, "level " + d.level);
                Assert.AreEqual(d.level <= 10 ? 3 : d.level <= 20 ? 4 : 5, d.bubblesOnScreen, "level " + d.level);
                bool hint = d.level <= 6 || d.level == 11 || d.level == 12 || (d.level >= 19 && d.level <= 22) || (d.level >= 26 && d.level <= 28)
                            || d.level == 31 || d.level == 38 || d.level == 45 || d.level == 47;
                Assert.AreEqual(hint, d.showPictureHint, "level " + d.level);
            }
            foreach (int mixed in new[] { 29, 30, 49, 50 })
                Assert.AreEqual(4, MathLevelDatabase.Get(mixed).operations.Length, "level " + mixed);
        }

        [Test]
        public void HarderLevelsStayKidSized()
        {
            // 31–50: answers up to 20 for + and −, tables up to 10 x 10, never anything bigger than 100.
            foreach (var d in MathLevelDatabase.All.Where(x => x.level > 30))
                foreach (int seed in Seeds)
                    foreach (var q in MathQuestionGenerator.Generate(d, seed))
                    {
                        Assert.LessOrEqual(q.Answer, 100, "level " + d.level + ": " + q.Text);
                        Assert.LessOrEqual(q.Left, 100, "level " + d.level + ": " + q.Text);
                    }
            // ...and each harder block really is harder than its easy counterpart.
            Assert.Greater(MathLevelDatabase.Get(31).addMaxSum, MathLevelDatabase.Get(10).addMaxSum);
            Assert.Greater(MathLevelDatabase.Get(38).subMaxMinuend, MathLevelDatabase.Get(18).subMaxMinuend);
            Assert.Greater(MathLevelDatabase.Get(45).mulFactorMax, MathLevelDatabase.Get(25).mulFactorMax);
            Assert.Greater(MathLevelDatabase.Get(47).divQuotientMax, MathLevelDatabase.Get(28).divQuotientMax);
        }

        static int Solve(MathQuestion q)
        {
            switch (q.Operation)
            {
                case MathQuestionGenerator.Add: return q.Left + q.Right;
                case MathQuestionGenerator.Subtract: return q.Left - q.Right;
                case MathQuestionGenerator.Multiply: return q.Left * q.Right;
                default: return q.Left / q.Right;
            }
        }
    }
}

namespace LetterPop
{
    /// <summary>One generated sum, e.g. "2 x 3 = ?" with answer 6 and three wrong answers to drop as bubbles.</summary>
    public class MathQuestion
    {
        public string Text { get; }
        public int Answer { get; }
        public int[] Distractors { get; }
        /// <summary>"add", "subtract", "multiply" or "divide".</summary>
        public string Operation { get; }
        public int Left { get; }
        public int Right { get; }

        public MathQuestion(string operation, int left, int right, string text, int answer, int[] distractors)
        {
            Operation = operation;
            Left = left;
            Right = right;
            Text = text;
            Answer = answer;
            Distractors = distractors;
        }
    }
}

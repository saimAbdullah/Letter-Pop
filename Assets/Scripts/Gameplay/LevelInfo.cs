using System;

namespace LetterPop
{
    /// <summary>One level: the letter it teaches plus its object word and picture ("A for Apple").</summary>
    [Serializable]
    public class LevelInfo
    {
        public string letter;
        public string word;
        /// <summary>File name (without extension) in Resources/Objects.</summary>
        public string sprite;
    }
}

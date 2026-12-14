using System;

namespace LetterPop
{
    /// <summary>JSON root of Resources/levels.json.</summary>
    [Serializable]
    public class LevelList
    {
        public LevelInfo[] levels;
    }
}

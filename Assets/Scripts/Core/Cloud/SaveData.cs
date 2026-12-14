using System;

namespace LetterPop
{
    /// <summary>The progress that goes to the cloud: stars of every level and the star points, as key/value pairs.</summary>
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public long savedAtUnix;
        public string[] keys;
        public int[] values;
    }
}

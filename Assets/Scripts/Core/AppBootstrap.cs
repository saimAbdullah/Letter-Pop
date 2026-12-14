using UnityEngine;

namespace LetterPop
{
    /// <summary>App-wide runtime settings applied once before the first scene loads.</summary>
    public static class AppBootstrap
    {
        public const int TargetFrameRate = 60;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            Application.targetFrameRate = TargetFrameRate;
            Screen.orientation = ScreenOrientation.Portrait;
        }
    }
}

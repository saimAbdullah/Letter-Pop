using UnityEngine;
using UnityEngine.SceneManagement;

namespace LetterPop
{
    /// <summary>Small static helper for async scene loading.</summary>
    public static class SceneLoader
    {
        // Unity holds async loads at 0.9 until activation is allowed.
        const float ReadyProgress = 0.9f;

        /// <summary>Starts loading a scene in the background without switching to it.</summary>
        public static AsyncOperation Preload(string sceneName)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;
            return op;
        }

        /// <summary>Loading progress from 0 to 1 (1 = ready to activate).</summary>
        public static float Progress(AsyncOperation op)
        {
            return op == null ? 0f : Mathf.Clamp01(op.progress / ReadyProgress);
        }

        public static bool IsReady(AsyncOperation op)
        {
            return op != null && op.progress >= ReadyProgress;
        }

        /// <summary>Switches to a scene that was started with <see cref="Preload"/>.</summary>
        public static void Activate(AsyncOperation op)
        {
            if (op != null) op.allowSceneActivation = true;
        }

        /// <summary>Loads a scene asynchronously and switches to it as soon as it is ready.</summary>
        public static AsyncOperation Load(string sceneName)
        {
            return SceneManager.LoadSceneAsync(sceneName);
        }
    }
}

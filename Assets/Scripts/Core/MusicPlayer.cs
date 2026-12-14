using UnityEngine;

namespace LetterPop
{
    /// <summary>
    /// Put one in each scene with that scene's music. The music lives on a single object that survives scene loads,
    /// so a scene asking for the same clip keeps it playing without a restart (Level select ↔ Game);
    /// a different clip (Home) replaces it.
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        [SerializeField] AudioClip clip;
        [SerializeField, Range(0f, 1f)] float volume = 0.45f;

        static AudioSource playing;

        /// <summary>The music that is playing now, or null. Used to duck it under voice lines.</summary>
        public static AudioSource Current => playing;

        void Awake()
        {
            if (clip == null) return;
            if (playing != null && playing.clip == clip)
            {
                playing.volume = volume;
                // Never restart a clip that is already under way: during a scene switch isPlaying can briefly read false.
                if (!playing.isPlaying && playing.time <= 0f) playing.Play();
                return;
            }
            if (playing != null) Destroy(playing.gameObject);

            var go = new GameObject("Music");
            DontDestroyOnLoad(go);
            playing = go.AddComponent<AudioSource>();
            playing.clip = clip;
            playing.loop = true;
            playing.playOnAwake = false;
            playing.volume = volume;
            playing.Play();
        }
    }
}

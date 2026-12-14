using UnityEngine;

namespace LetterPop
{
    /// <summary>
    /// Plays a short UI sound that keeps playing through a scene change (a tap that opens another screen).
    /// </summary>
    public static class UiSound
    {
        public static void Play(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;
            var go = new GameObject("UiSound");
            Object.DontDestroyOnLoad(go);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.PlayOneShot(clip, volume);
            Object.Destroy(go, clip.length + 0.1f);
        }
    }
}

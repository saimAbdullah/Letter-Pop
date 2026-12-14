using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>
    /// Plays a sprite sequence on a UI Image (e.g. the penguin in the level complete / failed dialogs).
    /// Loops, or with <c>playOnce</c> plays one time up to <c>stopFrame</c> and then rests on that frame.
    /// <see cref="Play"/> restarts it from the first frame and plays its sound. With <c>loopSound</c> the sound
    /// repeats with the animation and the frames follow the sound's clock, so the two never drift apart.
    /// </summary>
    public class FrameAnimation : MonoBehaviour
    {
        [SerializeField] Image image;
        [SerializeField] Sprite[] frames;
        [SerializeField] float framesPerSecond = 12f;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip sound;
        [Tooltip("Repeat the sound together with the animation (needs its own AudioSource).")]
        [SerializeField] bool loopSound;
        [Tooltip("Play the animation (and sound) one time, then stay on Stop Frame.")]
        [SerializeField] bool playOnce;
        [Tooltip("With Play Once: the frame it ends and rests on (-1 = the last frame).")]
        [SerializeField] int stopFrame = -1;

        float clock;
        bool done;

        public void Play()
        {
            clock = 0f;
            done = false;
            if (frames.Length > 0) image.sprite = frames[0];
            if (audioSource == null || sound == null) return;
            if (loopSound)
            {
                audioSource.clip = sound;
                audioSource.loop = !playOnce;
                audioSource.time = 0f;
                audioSource.Play();
            }
            else audioSource.PlayOneShot(sound);
        }

        void OnDisable()
        {
            if (loopSound && audioSource != null) audioSource.Stop();
        }

        void Update()
        {
            if (frames.Length == 0 || done) return;
            if (loopSound && audioSource != null && audioSource.isPlaying)
                clock = audioSource.time * framesPerSecond;
            else
                // Unscaled, so it still moves if the game is paused behind the dialog.
                clock += Time.unscaledDeltaTime * framesPerSecond;
            int stop = stopFrame < 0 || stopFrame >= frames.Length ? frames.Length - 1 : stopFrame;
            if (playOnce && clock >= stop)
            {
                done = true;
                image.sprite = frames[stop];
                return;
            }
            image.sprite = frames[(int)clock % frames.Length];
        }
    }
}

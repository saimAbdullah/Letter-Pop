using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>Plays a tap sound when the button on this object is clicked. The sound keeps playing if the click loads a scene.</summary>
    [RequireComponent(typeof(Button))]
    public class TapSound : MonoBehaviour
    {
        [SerializeField] AudioClip clip;
        [SerializeField, Range(0f, 1f)] float volume = 1f;

        void Awake() => GetComponent<Button>().onClick.AddListener(() => UiSound.Play(clip, volume));
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>Soft twinkle for a decorative sparkle (slow scale + fade, well under 3 Hz).</summary>
    public class SparkleTwinkle : MonoBehaviour
    {
        [SerializeField] float period = 2.2f;
        [SerializeField] float minScale = 0.7f;
        [SerializeField] float minAlpha = 0.55f;

        Graphic graphic;
        float phase;

        void Awake()
        {
            graphic = GetComponent<Graphic>();
            phase = Random.value * Mathf.PI * 2f;
            period *= Random.Range(0.8f, 1.2f);
        }

        void Update()
        {
            float k = 0.5f + 0.5f * Mathf.Sin(Time.time * 2f * Mathf.PI / period + phase);
            float s = Mathf.Lerp(minScale, 1f, k);
            transform.localScale = new Vector3(s, s, 1f);
            if (graphic != null)
            {
                Color c = graphic.color;
                c.a = Mathf.Lerp(minAlpha, 1f, k);
                graphic.color = c;
            }
        }
    }
}

using UnityEngine;

namespace LetterPop
{
    /// <summary>Gentle floating motion for a decorative bubble (slow bob + small sway).</summary>
    [RequireComponent(typeof(RectTransform))]
    public class BubbleFloat : MonoBehaviour
    {
        [SerializeField] float bobHeight = 14f;
        [SerializeField] float swayWidth = 6f;
        [SerializeField] float period = 3.6f;

        RectTransform rectTransform;
        Vector2 basePos;
        float phase;

        void Awake()
        {
            rectTransform = (RectTransform)transform;
            basePos = rectTransform.anchoredPosition;
            phase = Random.value * Mathf.PI * 2f;
            period *= Random.Range(0.85f, 1.15f);
        }

        void Update()
        {
            float t = Time.time * 2f * Mathf.PI / period + phase;
            rectTransform.anchoredPosition = basePos + new Vector2(Mathf.Sin(t * 0.5f) * swayWidth, Mathf.Sin(t) * bobHeight);
        }
    }
}

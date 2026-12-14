using UnityEngine;

namespace LetterPop
{
    /// <summary>
    /// Keeps a fixed-size design frame (e.g. 1080x1920) fully visible inside its parent by scaling it
    /// uniformly. Layouts built in design pixels then stay exact on any aspect ratio.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class ScaleToFit : MonoBehaviour
    {
        [SerializeField] Vector2 designSize = new Vector2(1080, 1920);

        RectTransform rectTransform;
        Vector2 lastParentSize;

        void OnEnable()
        {
            rectTransform = (RectTransform)transform;
            Apply();
        }

        void Update()
        {
            var parent = rectTransform.parent as RectTransform;
            if (parent != null && parent.rect.size != lastParentSize) Apply();
        }

        void Apply()
        {
            var parent = rectTransform.parent as RectTransform;
            if (parent == null) return;
            lastParentSize = parent.rect.size;
            rectTransform.anchorMin = rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.sizeDelta = designSize;
            rectTransform.anchoredPosition = Vector2.zero;
            float s = Mathf.Min(lastParentSize.x / designSize.x, lastParentSize.y / designSize.y);
            if (s > 0f) rectTransform.localScale = new Vector3(s, s, 1f);
        }
    }
}

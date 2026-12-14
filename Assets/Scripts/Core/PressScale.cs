using UnityEngine;
using UnityEngine.EventSystems;

namespace LetterPop
{
    /// <summary>Toy-like squash when a button is pressed. Put it on the button's RectTransform.</summary>
    public class PressScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] float pressedScale = 0.92f;
        [SerializeField] float speed = 18f;

        float target = 1f;
        Vector3 baseScale = Vector3.one;

        void OnEnable() { baseScale = Vector3.one; target = 1f; }

        public void OnPointerDown(PointerEventData eventData) => target = pressedScale;
        public void OnPointerUp(PointerEventData eventData) => target = 1f;
        public void OnPointerExit(PointerEventData eventData) => target = 1f;

        void Update()
        {
            float s = Mathf.Lerp(transform.localScale.x, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
            transform.localScale = baseScale * s;
        }
    }
}

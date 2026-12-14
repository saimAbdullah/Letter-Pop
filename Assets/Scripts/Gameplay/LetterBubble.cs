using System.Collections;
using TMPro;
using UnityEngine;

namespace LetterPop
{
    /// <summary>A falling letter bubble. Pooled by <see cref="BubbleSpawner"/>.</summary>
    public class LetterBubble : MonoBehaviour
    {
        [SerializeField] SpriteRenderer bubble;
        [SerializeField] SpriteRenderer glow;
        [SerializeField] SpriteRenderer sparkle;
        [SerializeField] SpriteRenderer streaks;
        [SerializeField] TMP_Text label;
        [SerializeField] Collider2D hitArea;
        [SerializeField] float swayAmplitude = 0.15f;
        [SerializeField] float swayFrequency = 1.4f;

        BubbleSpawner owner;
        Color color;
        float speed, baseX, phase, bottomY;
        Vector3 glowScale, sparkleScale;
        float labelSize;
        bool popping;

        /// <summary>What the bubble carries: a letter ("A", "a") or a number ("12").</summary>
        public string Letter { get; private set; }
        public bool IsPopping => popping;
        /// <summary>Fall speed in world units per second.</summary>
        public float FallSpeed => speed;

        void Awake()
        {
            glowScale = glow.transform.localScale;
            sparkleScale = sparkle.transform.localScale;
            labelSize = label.fontSize;
        }

        public void Launch(BubbleSpawner spawner, string letter, Color tint, Vector3 position, float fallSpeed, float removeBelowY)
        {
            owner = spawner;
            Letter = letter;
            color = tint;
            speed = fallSpeed;
            bottomY = removeBelowY;
            baseX = position.x;
            phase = Random.value * Mathf.PI * 2f;
            popping = false;

            label.text = letter;
            label.fontSize = letter.Length > 2 ? labelSize * 0.55f : letter.Length > 1 ? labelSize * 0.72f : labelSize;
            label.alpha = 1f;
            streaks.gameObject.SetActive(true);
            bubble.color = tint;
            transform.position = position;
            transform.localScale = Vector3.one;
            hitArea.enabled = true;
            SetHighlight(false);
            gameObject.SetActive(true);
        }

        /// <summary>Moves the bubble (keeps falling from there). Used by tests.</summary>
        public void Teleport(Vector3 position)
        {
            baseX = position.x;
            transform.position = position;
        }

        /// <summary>Golden glow for the bubble that carries the next needed letter.</summary>
        public void SetHighlight(bool on)
        {
            glow.gameObject.SetActive(on);
            sparkle.gameObject.SetActive(on);
        }

        void Update()
        {
            if (popping) return;

            float t = Time.time;
            var p = transform.position;
            p.y -= speed * Time.deltaTime;
            p.x = baseX + Mathf.Sin(t * swayFrequency + phase) * swayAmplitude;
            transform.position = p;

            if (glow.gameObject.activeSelf)
            {
                float pulse = 1f + 0.08f * Mathf.Sin(t * 5f);
                glow.transform.localScale = glowScale * pulse;
                sparkle.transform.localRotation = Quaternion.Euler(0f, 0f, t * 60f);
                sparkle.transform.localScale = sparkleScale * (0.85f + 0.15f * Mathf.Sin(t * 7f));
            }

            if (p.y < bottomY) owner.Release(this);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (popping || other.GetComponentInParent<PenguinController>() == null) return;
            // Only count bubbles that drop in from above, not ones brushing the side of the basket.
            if (transform.position.y < other.bounds.center.y) return;
            owner.NotifyCaught(this);
        }

        /// <summary>Pop animation, then back to the pool. Correct catches pop bigger.</summary>
        public void Pop(bool correct)
        {
            if (popping) return;
            popping = true;
            hitArea.enabled = false;
            streaks.gameObject.SetActive(false);
            SetHighlight(false);
            StartCoroutine(PopRoutine(correct));
        }

        IEnumerator PopRoutine(bool correct)
        {
            float duration = correct ? 0.22f : 0.3f;
            float grow = correct ? 1.6f : 1.25f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                transform.localScale = Vector3.one * Mathf.Lerp(1f, grow, k);
                bubble.color = new Color(color.r, color.g, color.b, 1f - k);
                label.alpha = 1f - k;
                yield return null;
            }
            owner.Release(this);
        }
    }
}

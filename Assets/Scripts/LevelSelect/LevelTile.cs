using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    public enum LevelTileState { Done, Current, Locked }

    /// <summary>One level box on the level select grid. The current level glows with spinning, pulsing rays.</summary>
    public class LevelTile : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image body;
        [SerializeField] TMP_Text number;
        [SerializeField] Image[] stars;
        [SerializeField] GameObject lockIcon;
        [SerializeField] GameObject playIcon;
        [SerializeField] RectTransform rays;
        [SerializeField] RectTransform[] sparkles;

        [Header("Current level animation")]
        [SerializeField] float raySpin = 22f;
        [SerializeField] float rayPulse = 0.08f;
        [SerializeField] float tileBob = 0.035f;
        [SerializeField] float speed = 3f;

        LevelTileState state;
        Image raysImage;
        float phase;

        public int Level { get; private set; }

        public void Setup(int level, LevelTileState tileState, int starCount, Sprite tile, Color face, Color outline, Action<int> onTap)
        {
            Level = level;
            state = tileState;
            body.sprite = tile;
            number.text = level.ToString();
            number.color = face;
            number.outlineColor = outline;
            number.outlineWidth = tileState == LevelTileState.Locked ? 0f : 0.22f;
            // Done tiles show the stars under the number, locked ones a padlock, the current one sits in the middle.
            number.rectTransform.anchoredPosition = new Vector2(0f, tileState == LevelTileState.Current ? 4f : 16f);

            for (int i = 0; i < stars.Length; i++)
                stars[i].gameObject.SetActive(tileState == LevelTileState.Done && i < starCount);
            LayoutStars(tileState == LevelTileState.Done ? Mathf.Min(starCount, stars.Length) : 0);

            lockIcon.SetActive(tileState == LevelTileState.Locked);
            playIcon.SetActive(tileState == LevelTileState.Current);
            rays.gameObject.SetActive(tileState == LevelTileState.Current);
            foreach (var s in sparkles) s.gameObject.SetActive(tileState == LevelTileState.Current);
            raysImage = rays.GetComponent<Image>();
            phase = UnityEngine.Random.value * 10f;

            button.interactable = tileState != LevelTileState.Locked;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onTap(level));
            gameObject.SetActive(true);
        }

        void LayoutStars(int count)
        {
            const float gap = 34f;
            for (int i = 0; i < count; i++)
            {
                var rt = stars[i].rectTransform;
                rt.anchoredPosition = new Vector2((i - (count - 1) * 0.5f) * gap, rt.anchoredPosition.y);
            }
        }

        void Update()
        {
            if (state != LevelTileState.Current) return;
            float t = Time.unscaledTime * speed + phase;

            rays.localRotation = Quaternion.Euler(0f, 0f, -Time.unscaledTime * raySpin);
            rays.localScale = Vector3.one * (1f + rayPulse * Mathf.Sin(t));
            if (raysImage != null) raysImage.color = new Color(1f, 1f, 1f, 0.85f + 0.15f * Mathf.Sin(t * 0.8f));
            body.rectTransform.localScale = Vector3.one * (1f + tileBob * Mathf.Sin(t * 1.3f));

            for (int i = 0; i < sparkles.Length; i++)
            {
                float k = Mathf.Sin(t * 1.7f + i * 2.1f);
                sparkles[i].localScale = Vector3.one * Mathf.Lerp(0.4f, 1.1f, k * 0.5f + 0.5f);
                sparkles[i].localRotation = Quaternion.Euler(0f, 0f, k * 25f);
            }
        }
    }
}

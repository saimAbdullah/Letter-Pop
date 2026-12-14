using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>The slim bar under the HUD: object picture plus one tile per letter. Tiles shrink for long words.</summary>
    public class WordBar : MonoBehaviour
    {
        [SerializeField] RectTransform bar;
        [SerializeField] RectTransform tileRow;
        [SerializeField] Image tileTemplate;
        [SerializeField] Image fruitIcon;
        [SerializeField] Image placeholderCircle;
        [SerializeField] TMP_Text placeholderLetter;
        [Tooltip("Letters/numbers without a picture are drawn in the logo style (no circle).")]
        [SerializeField] TMP_FontAsset logoFont;
        [SerializeField] Material logoMaterial;
        [SerializeField] float logoLetterSize = 120f;
        [SerializeField] Image sparkleTemplate;

        [Header("Tiles")]
        [SerializeField] Sprite emptyTile;
        [SerializeField] Sprite[] filledTiles;
        [SerializeField] Color[] filledOutline;
        [SerializeField] Color hintColor = new Color32(0x9C, 0xB0, 0xC4, 255);

        [Header("Layout (reference pixels)")]
        [SerializeField] float maxTile = 66f;
        [SerializeField] float gap = 6f;
        [SerializeField] float padding = 16f;
        [SerializeField] float iconSize = 96f;
        [SerializeField] float iconInside = 0.55f;
        [SerializeField] float maxWidth = 900f;
        [SerializeField] float pictureOnlySize = 140f;

        readonly List<Image> tiles = new List<Image>();
        readonly List<TMP_Text> letters = new List<TMP_Text>();
        float tileSize;

        /// <summary>Alphabets mode: only the object picture (no bar, no letter tiles). Missing pictures fall back to a coloured circle with the letter.</summary>
        public void ShowPictureOnly(Sprite picture, Color placeholderColor, string letter)
        {
            bar.gameObject.SetActive(false);
            tileRow.gameObject.SetActive(false);
            var iconRt = (RectTransform)fruitIcon.transform.parent;
            iconRt.anchoredPosition = new Vector2(0f, iconRt.anchoredPosition.y);
            iconRt.sizeDelta = new Vector2(pictureOnlySize, pictureOnlySize);

            fruitIcon.gameObject.SetActive(picture != null);
            placeholderCircle.gameObject.SetActive(picture == null);
            if (picture != null) fruitIcon.sprite = picture;
            else
            {
                placeholderCircle.enabled = false;
                placeholderLetter.text = letter;
                placeholderLetter.fontSize = letter.Length > 1 ? logoLetterSize * 0.8f : logoLetterSize;
                LogoLetter.Apply(placeholderLetter, placeholderColor, logoFont, logoMaterial);
            }
        }

        public void Build(string word, Sprite picture, Color placeholderColor)
        {
            int n = word.Length;
            float inside = iconSize * iconInside;
            tileSize = Mathf.Min(maxTile, (maxWidth - iconSize - padding * 2f - gap * (n - 1)) / n);
            float rowWidth = n * tileSize + (n - 1) * gap;
            float barWidth = inside + padding * 2f + rowWidth;
            float total = barWidth + iconSize - inside;

            // Centre icon + bar together; the icon overlaps the bar's left end like the reference.
            bar.sizeDelta = new Vector2(barWidth, bar.sizeDelta.y);
            bar.anchoredPosition = new Vector2(total * 0.5f - barWidth * 0.5f, bar.anchoredPosition.y);
            var iconRt = (RectTransform)fruitIcon.transform.parent;
            iconRt.anchoredPosition = new Vector2(-total * 0.5f + iconSize * 0.5f, iconRt.anchoredPosition.y);
            iconRt.sizeDelta = new Vector2(iconSize, iconSize);

            tileRow.sizeDelta = new Vector2(rowWidth, tileSize);
            tileRow.anchoredPosition = new Vector2(bar.anchoredPosition.x - barWidth * 0.5f + inside + padding + rowWidth * 0.5f, tileRow.anchoredPosition.y);

            fruitIcon.gameObject.SetActive(picture != null);
            placeholderCircle.gameObject.SetActive(picture == null);
            if (picture != null) fruitIcon.sprite = picture;
            else
            {
                placeholderCircle.color = placeholderColor;
                placeholderLetter.text = word.Substring(0, 1);
            }

            tileTemplate.gameObject.SetActive(false);
            for (int i = 0; i < n; i++)
            {
                var tile = Instantiate(tileTemplate, tileRow);
                tile.gameObject.SetActive(true);
                var rt = tile.rectTransform;
                rt.sizeDelta = new Vector2(tileSize, tileSize);
                rt.anchoredPosition = new Vector2(-rowWidth * 0.5f + tileSize * 0.5f + i * (tileSize + gap), 0f);
                tile.sprite = emptyTile;
                var text = tile.GetComponentInChildren<TMP_Text>();
                text.text = word[i].ToString();
                text.color = hintColor;
                text.fontSize = tileSize * 0.6f;
                tiles.Add(tile);
                letters.Add(text);
            }
        }

        public void Fill(int index)
        {
            if (index < 0 || index >= tiles.Count) return;
            int c = index % filledTiles.Length;
            tiles[index].sprite = filledTiles[c];
            letters[index].color = Color.white;
            letters[index].outlineWidth = 0.22f;
            letters[index].outlineColor = filledOutline.Length > c ? filledOutline[c] : Color.black;
            StartCoroutine(PopTile(tiles[index].rectTransform));
            StartCoroutine(Sparkle(tiles[index].rectTransform));
        }

        /// <summary>The header picture/circle, so the Numbers intro can fly into it.</summary>
        public RectTransform Icon => (RectTransform)fruitIcon.transform.parent;

        /// <summary>The big header letter/number shown when there is no picture (Families, Numbers).</summary>
        public TMP_Text IconLetter => placeholderLetter;

        public void Celebrate() => StartCoroutine(CelebrateRoutine());

        IEnumerator PopTile(RectTransform rt)
        {
            const float duration = 0.3f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                rt.localScale = Vector3.one * (1f + 0.4f * Mathf.Sin(k * Mathf.PI) * (1f - k * 0.5f));
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        IEnumerator Sparkle(RectTransform tile)
        {
            var s = Instantiate(sparkleTemplate, tile);
            s.gameObject.SetActive(true);
            var rt = s.rectTransform;
            rt.anchoredPosition = new Vector2(tileSize * 0.35f, tileSize * 0.35f);
            const float duration = 0.45f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                rt.localScale = Vector3.one * Mathf.Sin(k * Mathf.PI) * 1.2f;
                rt.localRotation = Quaternion.Euler(0f, 0f, k * 90f);
                yield return null;
            }
            Destroy(s.gameObject);
        }

        IEnumerator CelebrateRoutine()
        {
            var icon = (RectTransform)fruitIcon.transform.parent;
            const float duration = 1.4f;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                icon.localScale = Vector3.one * (1f + 0.25f * Mathf.Abs(Mathf.Sin(t * 9f)) * (1f - k));
                icon.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 14f) * 12f * (1f - k));
                for (int i = 0; i < tiles.Count; i++)
                    tiles[i].rectTransform.anchoredPosition = new Vector2(tiles[i].rectTransform.anchoredPosition.x,
                        Mathf.Max(0f, Mathf.Sin(t * 8f - i * 0.6f)) * 10f * (1f - k));
                yield return null;
            }
            icon.localScale = Vector3.one;
            icon.localRotation = Quaternion.identity;
        }
    }
}

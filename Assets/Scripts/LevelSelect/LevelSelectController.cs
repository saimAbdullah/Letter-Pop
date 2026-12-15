using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LetterPop
{
    /// <summary>
    /// Level select for the category chosen on Home (<see cref="GameController.RequestedMode"/>).
    /// Level 1 is always open; a level opens once the one before it has stars. The first open, unfinished level is "current".
    /// </summary>
    public class LevelSelectController : MonoBehaviour
    {
        [SerializeField] TMP_Text title;
        [SerializeField] TMP_Text pointsText;
        [SerializeField] ScrollRect scroll;
        [SerializeField] RectTransform grid;
        [SerializeField] LevelTile tileTemplate;
        [SerializeField] string gameScene = "Game";
        [SerializeField] string homeScene = "Home";
        [SerializeField] AudioClip tapClip;
        [Tooltip("Loading screen shown between a level tap and the game.")]
        [SerializeField] string loadingScene = "Splash";
        [SerializeField] float loadingDuration = 1.2f;
        [Tooltip("Mascot image; in Numbers and Math it shows the penguin with 1 2 3 in the basket.")]
        [SerializeField] Image mascot;
        [SerializeField] Sprite numbersMascot;

        [Header("Tiles")]
        [SerializeField] Sprite[] doneTiles;
        [Tooltip("Number outline per done tile colour (same order as Done Tiles).")]
        [SerializeField] Color[] doneOutlines;
        [SerializeField] Sprite currentTile;
        [SerializeField] Color currentFace = new Color32(0xF0, 0x41, 0x2F, 255);
        [SerializeField] Color currentOutline = new Color32(0xFF, 0xFF, 0xFF, 255);
        [SerializeField] Sprite lockedTile;
        [SerializeField] Color lockedFace = new Color32(0x5C, 0x63, 0x94, 255);

        readonly List<LevelTile> tiles = new List<LevelTile>();

        void Start()
        {
            Time.timeScale = 1f;
            var mode = GameController.RequestedMode;
            title.text = mode == GameMode.MathLevels ? "MATH" : mode.ToString().ToUpperInvariant();
            if ((mode == GameMode.Numbers || mode == GameMode.MathLevels) && mascot != null && numbersMascot != null)
            {
                mascot.sprite = numbersMascot;
                // Same width as the ABC penguin; the height follows this picture's (squarer) shape.
                var box = mascot.rectTransform;
                var r = numbersMascot.rect;
                box.sizeDelta = new Vector2(box.sizeDelta.x, box.sizeDelta.x * r.height / r.width);
            }
            pointsText.text = PlayerPrefs.GetInt(LevelDatabase.PointsKey, 0).ToString();

            int count = LevelDatabase.LevelCount(mode);
            int current = -1;
            tileTemplate.gameObject.SetActive(false);
            for (int level = 1; level <= count; level++)
            {
                int stars = PlayerPrefs.GetInt(LevelDatabase.StarsKey(mode, level), 0);
                bool open = level == 1 || PlayerPrefs.GetInt(LevelDatabase.StarsKey(mode, level - 1), 0) > 0;
                LevelTileState state;
                if (stars > 0) state = LevelTileState.Done;
                else if (open && current < 0) { state = LevelTileState.Current; current = level; }
                else state = LevelTileState.Locked;

                var tile = Instantiate(tileTemplate, grid);
                tile.name = "Level_" + level;
                int colour = (level - 1) % doneTiles.Length;
                switch (state)
                {
                    case LevelTileState.Done:
                        tile.Setup(level, state, stars, doneTiles[colour], Color.white, doneOutlines[colour], Play);
                        break;
                    case LevelTileState.Current:
                        tile.Setup(level, state, 0, currentTile, currentFace, currentOutline, Play);
                        break;
                    default:
                        tile.Setup(level, state, 0, lockedTile, lockedFace, Color.clear, Play);
                        break;
                }
                tiles.Add(tile);
            }
            ScrollTo(current > 0 ? current : 1);
        }

        void ScrollTo(int level)
        {
            Canvas.ForceUpdateCanvases();
            var layout = grid.GetComponent<GridLayoutGroup>();
            int columns = Mathf.Max(1, layout.constraintCount);
            float pitch = layout.cellSize.y + layout.spacing.y;
            // Show one row above the current one, so the top rows stay visible early on.
            float offset = Mathf.Max(0, (level - 1) / columns - 1) * pitch;
            float scrollable = grid.rect.height - scroll.viewport.rect.height;
            scroll.verticalNormalizedPosition = scrollable <= 0f ? 1f : 1f - Mathf.Clamp01(offset / scrollable);
        }

        bool leaving;

        void Play(int level)
        {
            if (leaving) return;
            leaving = true;
            GameController.RequestedLevel = level;
            UiSound.Play(tapClip);
            SplashController.LoadVia(loadingScene, gameScene, loadingDuration);
        }

        public void Back() => SceneLoader.Load(homeScene);
    }
}

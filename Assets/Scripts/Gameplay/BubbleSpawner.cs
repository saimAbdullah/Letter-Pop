using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LetterPop
{
    /// <summary>
    /// Spawns falling letter bubbles from a small pool. Guarantees the needed letter is on screen
    /// or arrives within <see cref="neededMaxWait"/> seconds. Difficulty is lerped from level 1 to level 26.
    /// </summary>
    public class BubbleSpawner : MonoBehaviour
    {
        [SerializeField] LetterBubble bubblePrefab;
        [SerializeField] int poolSize = 20;

        [Header("Difficulty: x = level 1, y = last level")]
        [SerializeField] Vector2 fallSpeed = new Vector2(1.9f, 3.8f);
        [SerializeField] Vector2 spawnInterval = new Vector2(0.85f, 0.45f);
        [SerializeField] Vector2Int distractorLetters = new Vector2Int(4, 12);
        [SerializeField] Vector2Int maxOnScreen = new Vector2Int(6, 12);
        [Tooltip("Chance that a regular spawn carries the needed letter (when none is on screen).")]
        [SerializeField] Vector2 neededChance = new Vector2(0.6f, 0.3f);
        [Tooltip("The needed letter is spawned at the latest after this many seconds.")]
        [SerializeField] Vector2 neededMaxWait = new Vector2(0.8f, 2f);
        [SerializeField] float speedJitter = 0.2f;
        [Tooltip("Random number of other bubbles (min, max) that fall before the needed one may appear, so finding it feels earned.")]
        [SerializeField] Vector2Int othersFirst = new Vector2Int(3, 6);

        [Header("Look")]
        [SerializeField] Color[] colors =
        {
            new Color32(0xFF, 0x8A, 0x3D, 255), new Color32(0xEC, 0x6F, 0xA6, 255), new Color32(0x4F, 0xA3, 0xE8, 255),
            new Color32(0x6C, 0xCB, 0x4A, 255), new Color32(0xA3, 0x74, 0xE8, 255), new Color32(0xFF, 0x6F, 0x91, 255),
            new Color32(0x2E, 0xC4, 0xB6, 255), new Color32(0xF2, 0x5C, 0x54, 255),
        };
        [SerializeField] float edgeMargin = 0.75f;

        public event Action<LetterBubble> Caught;

        readonly Stack<LetterBubble> pool = new Stack<LetterBubble>();
        readonly List<LetterBubble> active = new List<LetterBubble>();
        readonly List<string> distractors = new List<string>();
        Camera cam;
        bool running;
        string needed;
        float t01, timer, neededClock, lastX;
        int othersLeft;
        float speedScale;   // > 0: fixed speed = level-1 speed x this (Math levels)
        int maxOverride;    // > 0: fixed number of bubbles on screen (Math levels)

        public IReadOnlyList<LetterBubble> Active => active;

        /// <summary>When on, the needed letter gets the golden glow. Off for Families, where spotting the letter is the task.</summary>
        public bool HighlightNeeded { get; set; } = true;

        void Awake()
        {
            cam = Camera.main;
            for (int i = 0; i < poolSize; i++)
            {
                var b = Instantiate(bubblePrefab, transform);
                b.gameObject.SetActive(false);
                pool.Push(b);
            }
        }

        /// <summary>
        /// Starts spawning. <paramref name="choices"/> is every token of the mode (A–Z, a–z or 1–50);
        /// distractors are picked from it, never the needed one. Early levels also skip tokens found in <paramref name="avoid"/>.
        /// </summary>
        public void Begin(int level, int levelCount, IList<string> choices, string neededToken, string avoid)
        {
            t01 = levelCount > 1 ? Mathf.Clamp01((level - 1f) / (levelCount - 1f)) : 0f;
            needed = neededToken;

            distractors.Clear();
            var candidates = new List<string>();
            foreach (var c in choices)
                if (c != neededToken && (t01 >= 0.5f || avoid.IndexOf(c, StringComparison.Ordinal) < 0)) candidates.Add(c);
            int count = Mathf.RoundToInt(Mathf.Lerp(distractorLetters.x, distractorLetters.y, t01));
            while (distractors.Count < count && candidates.Count > 0)
            {
                int i = Random.Range(0, candidates.Count);
                distractors.Add(candidates[i]);
                candidates.RemoveAt(i);
            }

            othersLeft = distractors.Count > 0 ? Random.Range(othersFirst.x, othersFirst.y + 1) : 0;
            running = true;
            timer = 0.4f;
            neededClock = 0f;
        }

        /// <summary>
        /// Math levels bring their own difficulty: fall speed as a multiple of the level-1 speed and the bubbles on screen.
        /// Call before <see cref="Begin"/>.
        /// </summary>
        public void Configure(float fallSpeedMultiplier, int bubblesOnScreen)
        {
            speedScale = fallSpeedMultiplier;
            maxOverride = bubblesOnScreen;
        }

        public void SetNeeded(string letter)
        {
            needed = letter;
            neededClock = 0f;
            foreach (var b in active) b.SetHighlight(HighlightNeeded && !b.IsPopping && b.Letter == needed);
        }

        public void Stop()
        {
            running = false;
            for (int i = active.Count - 1; i >= 0; i--)
                if (!active[i].IsPopping) active[i].Pop(false);
        }

        void Update()
        {
            if (!running) return;
            float dt = Time.deltaTime;
            timer -= dt;

            if (NeededOnScreen() || othersLeft > 0) neededClock = 0f;
            else neededClock += dt;

            if (othersLeft == 0 && !NeededOnScreen() && neededClock >= Mathf.Lerp(neededMaxWait.x, neededMaxWait.y, t01))
            {
                Spawn(needed);
                timer = Interval();
                return;
            }

            if (timer > 0f) return;
            timer = Interval();
            int limit = maxOverride > 0 ? maxOverride : Mathf.RoundToInt(Mathf.Lerp(maxOnScreen.x, maxOnScreen.y, t01));
            if (active.Count >= limit) return;

            if (othersLeft > 0)
            {
                othersLeft--;
                Spawn(RandomDistractor());
                return;
            }
            bool giveNeeded = !NeededOnScreen() && Random.value < Mathf.Lerp(neededChance.x, neededChance.y, t01);
            Spawn(giveNeeded || distractors.Count == 0 ? needed : RandomDistractor());
        }

        float Interval() => Mathf.Lerp(spawnInterval.x, spawnInterval.y, t01) * Random.Range(0.85f, 1.15f);

        string RandomDistractor() => distractors[Random.Range(0, distractors.Count)];

        bool NeededOnScreen()
        {
            foreach (var b in active)
                if (!b.IsPopping && b.Letter == needed) return true;
            return false;
        }

        void Spawn(string letter)
        {
            if (pool.Count == 0) return;
            float halfW = cam.orthographicSize * cam.aspect - edgeMargin;
            float top = cam.transform.position.y + cam.orthographicSize;
            // With many bubbles falling, pick the spot farthest from the last one and from bubbles still near the top,
            // so new bubbles don't land on top of others.
            float x = 0f, best = -1f;
            for (int tries = 0; tries < 10; tries++)
            {
                float cx = Random.Range(-halfW, halfW);
                float gap = Mathf.Abs(cx - lastX);
                foreach (var other in active)
                {
                    var p = other.transform.position;
                    if (!other.IsPopping && p.y > top - 4f) gap = Mathf.Min(gap, Mathf.Abs(cx - p.x));
                }
                if (gap > best) { best = gap; x = cx; }
                if (gap > 1.4f) break;
            }
            lastX = x;

            float bottom = cam.transform.position.y - cam.orthographicSize;
            float baseSpeed = speedScale > 0f ? fallSpeed.x * speedScale : Mathf.Lerp(fallSpeed.x, fallSpeed.y, t01);
            float speed = baseSpeed * Random.Range(1f - speedJitter, 1f + speedJitter);
            // Never faster than a bubble right below in the same lane, so it can't catch up and overlap it.
            foreach (var other in active)
            {
                if (other.IsPopping || Mathf.Abs(other.transform.position.x - x) > 1.2f) continue;
                speed = Mathf.Min(speed, other.FallSpeed);
            }

            var b = pool.Pop();
            b.Launch(this, letter, colors[Random.Range(0, colors.Length)], new Vector3(x, top + 0.8f, 0f), speed, bottom - 1f);
            b.SetHighlight(HighlightNeeded && letter == needed);
            active.Add(b);
        }

        /// <summary>Test/debug helper: spawns a specific letter right away.</summary>
        public LetterBubble SpawnNow(string letter)
        {
            Spawn(letter);
            return active.Count > 0 ? active[active.Count - 1] : null;
        }

        public void NotifyCaught(LetterBubble b) => Caught?.Invoke(b);

        public void Release(LetterBubble b)
        {
            if (!active.Remove(b)) return;
            b.gameObject.SetActive(false);
            pool.Push(b);
        }
    }
}

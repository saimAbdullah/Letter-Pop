using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace LetterPop
{
    /// <summary>
    /// Moves the basket penguin left/right (touch drag, mouse, A/D, arrow keys) and picks the pose:
    /// left walk, right walk, or the centre pose with a gentle breathing scale.
    /// The CatchZone child is never touched, so the catch area stays fixed whatever the pose.
    /// </summary>
    public class PenguinController : MonoBehaviour
    {
        [Header("Sprites")]
        [SerializeField] SpriteRenderer body;
        [SerializeField] Sprite idleSprite;
        [Tooltip("Pose shown after a failed level.")]
        [SerializeField] Sprite sadSprite;
        [SerializeField] Sprite[] walkLeft;
        [SerializeField] Sprite[] walkRight;
        [SerializeField] float framesPerSecond = 12f;
        [Tooltip("Use the left walk frames for both directions, mirrored when walking right.")]
        [SerializeField] bool mirrorLeftForRight = true;

        [Header("Breathing (idle)")]
        [SerializeField] float breathAmount = 0.03f;
        [SerializeField] float breathPeriod = 2.2f;

        [Header("Movement")]
        [SerializeField] float maxSpeed = 9f;
        [Tooltip("How fast the penguin closes the gap to the finger (1/s).")]
        [SerializeField] float followGain = 8f;
        [Tooltip("Penguin travel per unit of finger slide (1 = moves exactly as far as the finger).")]
        [SerializeField] float dragSensitivity = 1.3f;
        [SerializeField] float screenMargin = 0.9f;
        [Tooltip("Height of the basket opening above the bottom edge of the screen (world units).")]
        [SerializeField] float heightAboveBottom = 1.85f;

        [Header("Pose switching (world units per second)")]
        [SerializeField] float walkStartSpeed = 0.6f;
        [SerializeField] float walkStopSpeed = 0.25f;

        Camera cam;
        float targetX;
        bool hasTarget;
        bool pressStartedOverUi;
        bool wasPressed;
        float dragStartFinger;
        float dragStartPenguin;
        float externalAxis;
        float lastX;
        float smoothedSpeed;
        int pose;          // -1 walking left, 0 idle, 1 walking right
        float frameClock;

        public bool InputEnabled { get; set; } = true;

        bool sad;

        /// <summary>Stops walking and switches to the sad pose (level failed).</summary>
        public void ShowSad()
        {
            sad = true;
            InputEnabled = false;
            hasTarget = false;
        }
        public int Pose => pose;

        void Start()
        {
            cam = Camera.main;
            var p = transform.position;
            p.y = -cam.orthographicSize + heightAboveBottom;
            transform.position = p;
            lastX = targetX = p.x;
            body.sprite = idleSprite;
        }

        /// <summary>Walk toward a world x position (used by touch, also handy for tests).</summary>
        public void MoveTo(float worldX)
        {
            targetX = worldX;
            hasTarget = true;
        }

        /// <summary>Steer like a key press: -1 left, 0 none, 1 right (used for tests).</summary>
        public void SetAxis(float axis) => externalAxis = Mathf.Clamp(axis, -1f, 1f);

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            float axis = ReadInput();
            float x = transform.position.x;
            if (axis != 0f)
            {
                x += axis * maxSpeed * dt;
                hasTarget = false;
            }
            else if (hasTarget)
            {
                float gap = targetX - x;
                float speed = Mathf.Min(Mathf.Abs(gap) * followGain, maxSpeed);
                x = Mathf.MoveTowards(x, targetX, speed * dt);
            }

            float half = cam.orthographicSize * cam.aspect - screenMargin;
            x = Mathf.Clamp(x, -half, half);
            transform.position = new Vector3(x, transform.position.y, transform.position.z);

            float velocity = (x - lastX) / dt;
            lastX = x;
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, velocity, 1f - Mathf.Exp(-12f * dt));
            UpdatePose();
            Animate(dt);
        }

        float ReadInput()
        {
            if (!InputEnabled) { wasPressed = false; return 0f; }

            float axis = externalAxis;
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) axis -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) axis += 1f;
            }

            bool pressed = false;
            Vector2 screen = default;
            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.isPressed)
            {
                pressed = true;
                screen = touch.primaryTouch.position.ReadValue();
            }
            else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                pressed = true;
                screen = Mouse.current.position.ReadValue();
            }

            // Track the press start ourselves so a missed "pressed this frame" can never leave stale anchors.
            bool justPressed = pressed && !wasPressed;
            wasPressed = pressed;
            if (justPressed)
            {
                pressStartedOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                dragStartFinger = cam.ScreenToWorldPoint(screen).x;
                dragStartPenguin = transform.position.x;
            }
            if (pressed && !pressStartedOverUi)
                Drag(cam.ScreenToWorldPoint(screen).x);

            return Mathf.Clamp(axis, -1f, 1f);
        }

        // Relative drag: slide the finger left and the penguin walks left (wherever the finger is on screen).
        void Drag(float fingerX)
        {
            float half = cam.orthographicSize * cam.aspect - screenMargin;
            float target = dragStartPenguin + (fingerX - dragStartFinger) * dragSensitivity;
            if (target > half || target < -half)
            {
                // Re-anchor at the edge so sliding back responds immediately.
                target = Mathf.Clamp(target, -half, half);
                dragStartPenguin = target;
                dragStartFinger = fingerX;
            }
            MoveTo(target);
        }

        void UpdatePose()
        {
            float speed = Mathf.Abs(smoothedSpeed);
            int dir = smoothedSpeed < 0f ? -1 : 1;
            int newPose = pose;
            if (pose == 0)
            {
                if (speed > walkStartSpeed) newPose = dir;
            }
            else if (speed < walkStopSpeed) newPose = 0;
            else if (dir != pose && speed > walkStartSpeed) newPose = dir;

            // The walk clock keeps running across short walks, so the whole loop (incl. the blink) gets seen.
            pose = newPose;
        }

        void Animate(float dt)
        {
            if (sad && sadSprite != null)
            {
                body.sprite = sadSprite;
                body.flipX = false;
                body.transform.localScale = Vector3.one;
                return;
            }
            if (pose == 0)
            {
                body.sprite = idleSprite;
                body.flipX = false;
                float b = 1f + breathAmount * 0.5f * (1f - Mathf.Cos(Time.time * Mathf.PI * 2f / breathPeriod));
                body.transform.localScale = new Vector3(b, b, 1f);
                return;
            }

            body.transform.localScale = Vector3.one;
            bool mirrored = pose > 0 && mirrorLeftForRight;
            Sprite[] frames = pose < 0 || mirrored ? walkLeft : walkRight;
            body.flipX = mirrored;
            if (frames == null || frames.Length == 0) return;
            frameClock += dt * framesPerSecond;
            body.sprite = frames[(int)frameClock % frames.Length];
        }
    }
}

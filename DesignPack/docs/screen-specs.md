# Screen Specifications & Interaction Notes

**Canvas:** `390 × 844 pt` portrait (`1170 × 2532 px` at 3x)  
**Navigation Flow:**  
`Splash → Home → Play → Alphabet Journey (Level Select) → Tutorial / Game Screen → Feedback → Level Complete → Next Level / Replay / Sticker Book → Home`  
*(Settings accessible from Home; Parent Area accessible only via Parent Gate from Home.)*

---

## Screen 01 — Splash / Loading (`screen_01_splash.png`)
- **Purpose:** Warm, reassuring 1.5–2.0s brand entrance while core assets load locally.
- **Elements:** Soft Sunny Meadow sky backdrop, centered **Letter POP** chunky bubble logo, waving **ZUNO** mascot, simple rounded progress bar (`#FFD93D` fill inside `#FFF8E7` capsule). Minimal text ("Loading...").
- **Interaction:** Auto-advances to Home once initial assets are ready. No user tap required.

## Screen 02 — Home (`screen_02_home.png`)
- **Purpose:** Joyful, uncluttered launchpad for pre-readers.
- **Elements:**
  - Top bar: Settings gear button (left, `52×52 pt`), Parent Area button (right, `44×44 pt` with parent icon + tiny lock indicator to discourage accidental child taps).
  - Center hero: **Letter POP** title badge + animated ZUNO holding an Apple basket.
  - Primary CTA: Giant chunky Tangerine **`PLAY`** button (`240×72 pt`) with white play icon — unmistakable focal point.
  - Learning Categories row (2×2 compact cards below Play):
    - **Alphabet A–Z** (Unlocked, Mint Green active badge, progress `5/26`)
    - **Numbers 1–10** (Locked, soft lavender/slate, "Coming Soon" pill)
    - **Shapes & Colours** (Locked, "Coming Soon" pill)
    - **Sticker Book** (Unlocked shortcut with star count badge)
- **Rules:** Zero ads, zero shop icons, zero external web links.

## Screen 03 — Alphabet Journey / Level Select (`screen_03_level_select.png`)
- **Purpose:** Friendly visual path showing all 26 letters grouped across 5 colorful worlds without dense menus.
- **Elements:**
  - Top bar: Back button (left), "Alphabet Journey" pill title, total Stars counter (right).
  - Winding meadow-to-night trail displaying large circular letter nodes (`68×68 pt`):
    - **Completed (`A–D`):** Mint Green fill, bold letter, 1–3 golden stars beneath, mini object badge.
    - **Current / Available (`E`):** Bright Tangerine/Yellow pulsing ring, bouncy ZUNO pin sitting next to it.
    - **Locked (`F–Z`):** Soft frosted Cream/Slate with subtle lock icon (friendly, never dark).
  - World header banners ("World 1: Sunny Meadow • A–E", "World 2: Sandy Beach • F–J", etc.).
- **Interaction:** Vertical scroll along the path; tapping any unlocked node starts that level immediately.

## Screen 04 — Tutorial (`screen_04_tutorial.png`)
- **Purpose:** Teach drag-to-catch mechanic within 5 seconds for first-time 3-year-olds.
- **Elements:**
  - Identical layout to Game Screen (Level 01: `A → Apple`), plus:
  - Soft voice speech bubble at top: `"Drag ZUNO to catch A!"`
  - Only 1 glowing `A` tile slowly descending in clear view (with 1 distant distractor `B`).
  - Animated translucent white-gloved **hand-drag indicator** with curved dashed left-right arrows directly over the lower basket drag zone.
- **Interaction:** Hand hint fades away smoothly the instant the child touches and moves the basket.

## Screen 05 — Game Screen (3 Exported States)
- **`screen_05a_game_ready.png` (`READY`):** Top bar (Pause left, `"Level 1 • A"` center pill, Replay Audio button right). ZUNO + basket centered at bottom with **Apple illustration + large `"A"` badge** visibly paired inside/above the basket. Soft prompt ribbon `"Find the letter A for Apple!"`. No letters falling yet.
- **`screen_05b_game_playing.png` (`PLAYING`):** Playfield active with 2–3 falling letter tiles (`A` with golden glow + star badge, plus distractors `B` and `M`) spaced cleanly across lanes so they never overlap the target object. Basket dragged slightly left to line up under `A`.
- **`screen_05c_game_catch.png` (`CATCH`):** Moment of overlap inside basket catch zone. ZUNO switches to `mascot_catch`, `A` tile snaps into golden sparkle ring at basket mouth, crisp visual confirmation starts immediately.
- **Layout Invariants:**
  - Target object (`Apple`) + Target letter (`A`) remain **visible together at all times**.
  - Optional left/right large tap buttons appear in bottom corners only when enabled in Settings.
  - Basket clamped cleanly to `[56 pt .. 334 pt]` horizontal play bounds.

## Screen 06 — Correct Feedback Overlay (`screen_06_correct.png`)
- **Purpose:** Immediate, warm, non-distracting celebration (`CORRECT_FEEDBACK`).
- **Elements:** Semi-transparent sunny tint over paused playfield; Mint Green rounded badge with bold white **Checkmark** + golden sparkles; ZUNO in `mascot_happy` jump pose; big paired display **`A` + Apple**; warm praise text `"Amazing! A is for Apple!"` (spoken aloud).
- **Rules:** Multi-channel (green + checkmark + sparkles + happy mascot + chime + praise voice). Auto-advances to next target or Level Complete after ~1.8s (or tap to continue).

## Screen 07 — Incorrect Feedback Overlay (`screen_07_incorrect.png`)
- **Purpose:** Calm, zero-shame gentle nudge (`INCORRECT_FEEDBACK`), returning smoothly to `PLAYING`.
- **Elements:** Caught wrong tile (`B`) bounces gently aside with warm Tangerine soft halo; floating friendly Cream/Tangerine pill with a **Lightbulb hint icon** + `"Good try! Look for A"` + Apple + `A` reminder; ZUNO in encouraging `mascot_try_again` pose.
- **Rules:** **No red X, no harsh buzzer, no points lost, no hearts/lives lost.** Clears within ~1.4s and resumes play seamlessly.

## Screen 08 — Level Complete (`screen_08_level_complete.png`)
- **Purpose:** Rewarding natural stopping point with clear replay/next choices.
- **Elements:** Soft pastel confetti ribbon, celebratory `mascot_happy`, 3 large golden stars (`star_filled`), spotlight card showing the letter learned (**`A` — Apple**) + newly unlocked **Apple Sticker** preview, and two huge tactile buttons: **`NEXT LEVEL`** (primary Tangerine with next arrow) and **`REPLAY`** (secondary Sky Blue) plus a Home icon button.

## Screen 09 — Sticker Book / Rewards (`screen_09_rewards.png`)
- **Purpose:** Cosmetic, non-essential collection gallery that motivates repeated play.
- **Elements:**
  - Top bar: Back button, "Sticker Book" header, progress pill (`5 / 26 Stickers`).
  - Two clean tabs: **Stickers (A–Z)** and **ZUNO Outfits (Accessories)**.
  - 3-column pastel Cream sticker album grid: collected stickers (`A–E`) shine in full color with gold corners; uncollected (`F–Z`) appear as friendly dotted silhouettes with their letter label.
  - Accessory strip lets kids tap to dress up ZUNO (Party Hat, Crown, Bow Tie, Star Glasses, Cape, Flower).

## Screen 10 — Parent Gate (`screen_10_parent_gate.png`)
- **Purpose:** Child-safe barrier (FR-12) keeping settings/privacy/reset unreachable by accidental child taps.
- **Elements:** Dimmed backdrop, calm Cream modal titled `"Grown-Ups Only"`, friendly lock illustration, simple adult math challenge (`"What is 4 + 5?"`) with 3 large number buttons (`7`, `9`, `12`), plus an instruction note `"Parents: answer to open Parent Area"`, and a clear Cancel (`Back`) button.

## Screen 11 — Parent Area (`screen_11_parent_area.png`)
- **Purpose:** Clear progress overview, privacy transparency, and safe management controls for parents/caregivers.
- **Elements:**
  - Clean structured dashboard on Cream cards:
    - **Learning Progress Summary:** Letters mastered (`5 / 26`), Total Stars (`14`), Time Played This Week (`24 min`), Letters to Practice Next (`C, E`) — factual, encouraging, **never ranks or labels the child**.
    - **Quick Audio & Language Controls:** Voice Language (`English - US`), Audio shortcuts.
    - **Privacy & Child Safety Card:** Plain-language notice (`"100% Offline • No Ads • No Personal Data Collected"` + Privacy Policy summary).
    - **Reset Local Progress:** Secondary guarded button (requires confirmation dialog) per FR-14.

## Screen 12 — Settings (`screen_12_settings.png`)
- **Purpose:** Independent audio, narration, and accessibility controls (FR-10, FR-11).
- **Elements:**
  - **Audio Channels (Independent Toggles):**
    - Music (`ON/OFF` + icon)
    - Voice Narration (`ON/OFF` + icon)
    - Sound Effects (`ON/OFF` + icon)
  - **Narration Language:** Selector pill (`English (US)` — localisation-ready).
  - **Accessibility & Controls:**
    - Control Mode: `Drag Basket` (default) vs `Left/Right Tap Buttons`
    - `Reduced Motion` toggle (`OFF/ON`)
  - Footer links (gated/parent-friendly): Privacy Notice & Help Info.

## Screen 13 — Pause Overlay (`screen_13_pause.png`)
- **Purpose:** Cleanly halts falling letters, timers, and spawners without corrupting level state (FR-09).
- **Elements:** Frosted dark-navy translucent scrim over frozen game screen; centered Cream card with cozy `mascot_sleepy`, `"Game Paused"` heading, giant green **`RESUME`** button, secondary **`RESTART`** button, **`HOME`** button, and quick Mute Music / SFX icons.

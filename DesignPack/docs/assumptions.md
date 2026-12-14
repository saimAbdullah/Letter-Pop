# Design & Product Assumptions

**Project:** Letter POP — Kids Learning Game App (Alphabet Matching MVP)  
**Source of Truth:** `Letter POP Learning Application ADD.pdf` (v1.0, 30 November 2026)  
**Phase:** UI/UX & Game-Art Design Baseline (No Unity code)  
**Status:** Autonomous defaults selected per Section 15; pending stakeholder sign-off before production.

---

## 1. Stakeholder Open Decisions & Selected Defaults

| # | Open Decision (Doc Sec. 15) | Selected Design Default | Rationale & Sign-Off Owner |
|---|-----------------------------|-------------------------|----------------------------|
| 1 | **Working Title** | **Letter POP** (working title from document filename; editable in text/logo layer) | Keeps UI copy concrete for mockups while remaining easy to swap. *Owner: Product Owner / Stakeholders* |
| 2 | **Final Mascot** | **ZUNO** — friendly baby mint-green dinosaur with warm yellow belly, soft rounded silhouette, and expressive face. Delivered as both 7 full poses and 14 modular transparent rigging parts. | Directly follows brief default; modular rigging allows swapping to any approved studio mascot later without redoing layout. *Owner: Stakeholder Approval* |
| 3 | **Target Age Range** | **3–7 years** (pre-readers and early readers) | Drives minimum 56–72 pt touch targets, minimal UI text, voice-first instructions, and forgiving catch zones. *Owner: Product / Learning Lead* |
| 4 | **Orientation & Canvas** | **Portrait mobile (`390 × 844` logical pt)** exported at **3x master (`1170 × 2532 px`)**, plus `@2x` (`780 × 1688 px`) and `@1x` (`390 × 844 px`). | Matches modern Android/iOS tall portrait aspect ratio (19.5:9) with generous top/bottom safe areas for notches and gesture bars. *Owner: Product Owner* |
| 5 | **Initial Platform** | **Android-first** with **iOS-ready** safe-area layout (44 pt top notch clearance, 34 pt bottom home-indicator clearance). | Ensures single asset pipeline works cleanly on both stores. *Owner: Stakeholders* |
| 6 | **Language & Localisation** | **English (`en-US`)** for MVP UI & voice prompts; all game art PNGs (mascots, objects, icons, stickers, backgrounds) contain **zero baked text** except uppercase `A–Z` letter tiles and full-screen mockups. | Satisfies FR-11 localisation without redrawing artwork. *Owner: Content Lead* |
| 7 | **Letter Format** | **Uppercase A–Z** for MVP (26 letters, 26 familiar objects). Phonics and lowercase deferred to Phase 2. | Matches Section 6 & 15 MVP scope. *Owner: Learning Lead* |
| 8 | **Primary & Alternative Input** | **Primary:** Direct horizontal touch-and-drag anywhere on the lower playfield. **Alternative:** Optional Left/Right large tap buttons (toggleable in Settings). | Provides smooth ergonomic play for small hands plus accessibility fallback. *Owner: UX / Developer* |
| 9 | **Reward System** | **Non-purchasable stars (1–3 per level), 26 A–Z collectible stickers, and 6 cosmetic ZUNO accessories** (party hat, crown, bow tie, star glasses, cape, flower). Zero IAP/monetisation. | Rewards effort and curiosity without paywalls or dark patterns. *Owner: Product Owner* |
| 10 | **Monetisation & Child Safety** | **No ads, no IAPs, no child accounts, no chat, no external links in child flows.** Local progress storage only. | Meets Google Play Families and Apple Kids Category baselines (Section 11). *Owner: Stakeholders / Legal* |
| 11 | **Connectivity** | **100% offline-capable** for all core A–Z levels, audio, and local progress. | Meets FR-13 offline requirement. *Owner: Technical Lead* |

---

## 2. Gameplay & Pedagogical Assumptions

1. **Round Structure & Progression (26 Levels):**
   - **Level 01 (Tutorial):** `A → Apple`. Guided hand-drag hint, slow fall speed, 2 distractors (`B`, `M`), 1 correct catch completes.
   - **Early Levels (Levels 01–05, A–E):** Apple, Ball, Cat, Dog, Elephant. Slow fall speed (`110–130 pt/s`), `1.8s` spawn interval, max 2 active letters, 2–3 distractors. Visually confusing pairs (e.g., `B/D`, `C/G`, `E/F`) are excluded from distractors in early stages.
   - **Middle Levels (Levels 06–15, F–O):** Fish through Orange. Moderate fall speed (`145–165 pt/s`), `1.5s` spawn interval, max 3 active letters, 3–4 distractors.
   - **Later MVP Levels (Levels 16–26, P–Z):** Penguin through Zebra. Slightly faster (`170–190 pt/s`, capped at a child-friendly speed), `1.3s` spawn interval, max 3 active letters, 4–5 distractors. Never relies on speed alone.
   - **5 World Themes (`bg_game_01..05`):**
     - Levels 1–5 (`A–E`): `bg_game_01` — Sunny Meadow
     - Levels 6–10 (`F–J`): `bg_game_02` — Sandy Beach
     - Levels 11–15 (`K–O`): `bg_game_03` — Candy Clouds Sunset
     - Levels 16–20 (`P–T`): `bg_game_04` — Rainbow Forest
     - Levels 21–26 (`U–Z`): `bg_game_05` — Magic Night Sky
2. **Forgiving Catch Zone:**
   - The basket catch hitbox extends **12% wider horizontally** and **18% taller above the basket rim** than the visual opening, documented via `basket_catch_zone.png`.
   - Once any falling letter overlaps the catch zone, it is marked `caught = true` immediately to prevent double triggers.
3. **Star Rating Without Punishment:**
   - Completing a level always awards at least **1 star** (never 0 stars, never fail screen).
   - 0 retries = 3 stars; 1 retry = 2 stars; 2+ retries = 1 star (gentle encouragement, never subtracts previously earned stars).
4. **Parent Gate Mechanic:**
   - Uses a **hold-for-3-seconds + simple adult math check** (e.g., `"4 + 5 = ?"` with 3 large choices, or `"Tap the numbers in order"`). Prevents accidental child entry while staying effortless for adults.
5. **Accessibility & Reduced Motion:**
   - Every feedback state uses **3 channels**: icon/symbol + colour + audio/animation.
   - Reduced-motion toggle disables background parallax, confetti bursts, and tile bobbing, replacing them with gentle cross-fades and static check/hint badges.
   - Target letter tile gets a **golden halo + top-right star badge** (never colour-only).
   - No countdown timers anywhere in MVP.

---

## 3. Asset & Technical Assumptions

1. **Master Scale & Downscaling:**
   - All master assets are authored at **3x** (`assets/<category>/3x/<name>.png`).
   - `@2x` (`assets/<category>/2x/<name>@2x.png`) is scaled to 66.67% (exact `2/3` of 3x).
   - `@1x` (`assets/<category>/1x/<name>@1x.png`) is scaled to 33.33% (exact `1/3` of 3x).
2. **Transparency & Format:**
   - 100% PNG (RGBA 8-bit/channel). Zero SVG files delivered.
   - Backgrounds (`1170 × 2532 px`) and full-screen mockups (`1170 × 2532 px`) are opaque RGB/RGBA; all characters, parts, basket, objects, letter tiles, UI icons, VFX, and rewards have clean alpha transparency.
3. **Typography:**
   - Primary display & letter-tile font: **Arial Rounded MT Bold** (fallback stack: `'SF Pro Rounded', 'Nunito', 'Fredoka', 'Arial Rounded MT Bold', sans-serif`) for thick, open, unambiguous uppercase letterforms (distinct `I`, `J`, `Q`, `G`, `M`, `W`).
4. **Object Set (A–Z Defaults for Content Lead Approval):**
   - `A` Apple, `B` Ball, `C` Cat, `D` Dog, `E` Elephant, `F` Fish, `G` Grapes, `H` Hat, `I` Ice cream, `J` Jellyfish, `K` Kite, `L` Lion, `M` Moon, `N` Nest, `O` Orange, `P` Penguin, `Q` Queen's crown, `R` Rainbow, `S` Sun, `T` Turtle, `U` Umbrella, `V` Van, `W` Watermelon, `X` Xylophone, `Y` Yo-yo, `Z` Zebra.
   - *Note for Content Lead:* Review `Q` (Queen's crown) and `X` (Xylophone) with target-region educators for age 3–7 recognition.

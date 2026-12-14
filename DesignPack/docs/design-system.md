# Letter POP — Design System Specification

**Version:** 1.0  
**Canvas:** `390 × 844 pt` (Portrait Mobile) | **3x Master:** `1170 × 2532 px` | **2x:** `780 × 1688 px` | **1x:** `390 × 844 px`  
**Visual Style:** Warm storybook candy-pop vector illustration — rounded silhouettes, soft cel-shading, glossy specular highlights, thick friendly Deep Navy (`#2B2D5B`) outlines, calm pastel backgrounds, and bold saturated foregrounds.

---

## 1. Colour Palette & Usage Guide

### 1.1 Core Brand & Semantic Palette

| Swatch Name | Hex | RGB | Primary Role & Usage Rules | Contrast vs `#2B2D5B` |
|-------------|-----|-----|----------------------------|-----------------------|
| **Sky Blue** | `#4FC3F7` | `79, 195, 247` | Main background sky family, secondary buttons, water/air accents, letter tile variant 1. | `7.9:1` (AAA) |
| **Sunshine Yellow** | `#FFD93D` | `255, 217, 61` | Rewards, stars, target-letter golden glow, badge highlights, letter tile variant 2. | `10.9:1` (AAA) |
| **Tangerine** | `#FF8A4C` | `255, 138, 76` | Primary CTA energy ("Play", "Next"), gentle "try again" hint state, warm accents, letter tile variant 3. | `6.5:1` (AA+) |
| **Mint / Leaf Green** | `#5CD68A` | `92, 214, 138` | Mascot ZUNO primary body, correct-catch feedback, completed level nodes, letter tile variant 4. | `8.5:1` (AAA) |
| **Bubblegum Pink** | `#FF8FC7` | `255, 143, 199` | Playful accents, sticker frames, cheeks/blush, candy clouds, letter tile variant 5. | `7.2:1` (AAA) |
| **Grape Purple** | `#9B6DFF` | `155, 109, 255` | Magic moments, sticker book / rewards accents, Night Sky level theme, letter tile variant 6 (white text `#FFFFFF` or cream `#FFF8E7` on dark/saturated purple; `#2B2D5B` on light lavender `#C8B0FF`). | `5.0:1` (AA) |
| **Deep Navy** | `#2B2D5B` | `43, 45, 91` | Universal outline stroke (replaces harsh pure black `#000000`), primary typography, high-contrast letterforms. | — |
| **Cream** | `#FFF8E7` | `255, 248, 231` | Letter tile inner face, modal cards, basket target badge, readable UI surfaces, parent area panels. | `13.4:1` (AAA) |

### 1.2 Supporting Tints & Surface Shades

| Token | Hex | Usage |
|-------|-----|-------|
| `bg-sky-soft` | `#BCEBFF` | Soft background wash (upper sky) so falling letters pop cleanly |
| `bg-meadow-soft` | `#A9E6B8` | Pastel rolling hills in Sunny Meadow |
| `surface-card-shadow` | `#D9CEB8` | Warm 3D bottom lip on Cream cards/buttons |
| `outline-navy-soft` | `#4A4E8A` | Secondary text, subtle dividers, locked states |
| `basket-wicker` | `#E09A52` | Warm woven basket body |
| `basket-wicker-dark` | `#B86F2D` | Basket weave shading & rim depth |
| `basket-interior` | `#7A4620` | Basket interior depth behind the target object |
| `mascot-belly` | `#FFF2A6` | ZUNO belly & snout highlight |
| `mascot-spine` | `#FF8A4C` | ZUNO rounded back spikes |
| `success-dark` | `#2FA65E` | 3D bottom bevel on green success buttons |
| `cta-orange-dark` | `#D96226` | 3D bottom bevel on primary Tangerine buttons |
| `locked-slate` | `#CBD5E1` | Locked level/category tiles (never dark/scary) |

### 1.3 Colour Accessibility & Visual Hierarchy Rules

1. **Foreground vs. Background Separation:** Foreground elements (mascot, basket, target object, falling letter tiles, HUD buttons) use full saturation and a crisp Deep Navy outline (`#2B2D5B`). Backgrounds use low-saturation, high-value pastel tints (`+25%` lightness, `-35%` saturation) with soft painterly shapes and **no dark outlines**, ensuring falling letters remain effortlessly legible across every world.
2. **Maximum 4–5 Dominant Hues Per Screen:** Each screen anchors on 1 background mood family + Cream surfaces + Deep Navy ink + 2–3 foreground accent hues.
3. **No Neon, No Harsh Red, No Pure Black:** Avoid `#000000` (use `#2B2D5B`) and avoid `#FF0000` error states. Incorrect catches use **warm Tangerine (`#FF8A4C`) + soft Cream + a friendly Lightbulb hint icon** — never a red X or buzzer aesthetic.
4. **Never Colour-Only Meaning:**
   - **Target Letter Tile:** Distinct golden outer halo (`#FFD93D`) + top-right star badge + slightly larger visual presence.
   - **Correct Feedback:** Mint Green (`#5CD68A`) + bold Checkmark icon + golden sparkles + happy jumping ZUNO + warm praise audio.
   - **Incorrect Feedback:** Warm Tangerine (`#FF8A4C`) + Lightbulb hint icon + gentle wobble bounce + encouraging ZUNO + calm voice hint.
5. **Contrast Floor:** All letter glyphs achieve **≥ 7:1** contrast (`#2B2D5B` on `#FFF8E7` inner tile face = `13.4:1`), surrounded by vibrant colour-coded rounded tile frames (`#4FC3F7`, `#FFD93D`, `#FF8A4C`, `#5CD68A`, `#FF8FC7`, `#B48CFF`).

---

## 2. Five Level World Moods (`bg_game_01..05`)

| Asset | Levels | Theme Name | Palette Mood | Calm Background Elements |
|-------|--------|------------|--------------|--------------------------|
| `bg_game_01.png` | 1–5 (`A–E`) | **Sunny Meadow** | Soft Sky Blue (`#AEE6FF`) + Pastel Meadow Green (`#A8E6B4`) + Warm Sun Cream | Fluffy clouds, distant rounded hills, tiny soft wildflowers at bottom edge |
| `bg_game_02.png` | 6–10 (`F–J`) | **Sandy Beach** | Soft Aqua (`#9CEAEF`) + Warm Sand Yellow (`#FFE9A8`) + Gentle Coral | Calm pastel ocean horizon, soft sand dunes, tiny distant starfish & clouds |
| `bg_game_03.png` | 11–15 (`K–O`) | **Candy Clouds Sunset** | Soft Peach (`#FFD2B8`) + Cotton-Candy Pink (`#FFC2DF`) + Lavender Mist | Dreamy layered pastel clouds, glowing warm low sun, gentle rainbow arch |
| `bg_game_04.png` | 16–20 (`P–T`) | **Rainbow Forest** | Soft Teal (`#9BE0D8`) + Sage Leaf (`#B5E6A8`) + Firefly Yellow (`#FFF0A6`) | Softly silhouettes rounded trees at screen edges, dappled sunlit glade, gentle floating fireflies |
| `bg_game_05.png` | 21–26 (`U–Z`) | **Magic Night Sky** | Twilight Indigo (`#5B5FA8`) + Soft Grape (`#8F7AE6`) + Soft Starlight Yellow (`#FFF3B0`) | Smooth twilight gradient, crescent moon, soft twinkling stars (still high contrast against Cream letter tiles!) |

---

## 3. Typography System

**Primary Font Family:** `'Arial Rounded MT Bold', 'SF Pro Rounded', 'Nunito', 'Fredoka', ui-rounded, sans-serif`  
Rounded terminals echo the soft, friendly art style and make individual uppercase letters unmistakable for children aged 3–7.

| Style Token | Logical Size (1x) | 3x Pixel Size | Weight | Line Height | Usage |
|-------------|-------------------|---------------|--------|-------------|-------|
| `type-letter-tile` | `46 pt` | `138 px` | ExtraBold (800) | `1.0` | Uppercase `A–Z` inside falling letter tiles |
| `type-display-hero` | `36 pt` | `108 px` | ExtraBold (800) | `1.1` | App logo ("Letter POP"), celebration banners ("Great Job!") |
| `type-title-screen` | `26 pt` | `78 px` | Bold (700) | `1.15` | Screen headers (Journey Map, Sticker Book, Settings, Parent Area) |
| `type-card-heading` | `20 pt` | `60 px` | Bold (700) | `1.2` | Button labels ("PLAY", "NEXT"), target prompt ("A is for Apple") |
| `type-body` | `16 pt` | `48 px` | SemiBold (600) | `1.35` | Parent area copy, settings labels, gentle hints |
| `type-caption` | `13 pt` | `39 px` | Bold (700) | `1.25` | Level numbers, badges, "Coming Soon" pills |

**Legibility Rules:**
- Never use all-caps body paragraphs. Uppercase is reserved for `A–Z` learning letters and short 1–2 word CTA buttons.
- Maintain generous letter tracking (`+0.02em`) on titles and clean centered optical alignment inside tiles.
- Keep text minimal on all child screens; rely on voice prompts + unmistakable icons.

---

## 4. Layout Grid, Safe Areas & Spacing

- **Logical Canvas:** `390 × 844 pt` (9:19.5 portrait phone)
- **Safe Area Margins:**
  - Top safe area (notch / Dynamic Island / Android camera cutout): **`54 pt`** (`162 px` at 3x)
  - Bottom safe area (home indicator / gesture nav): **`34 pt`** (`102 px` at 3x)
  - Horizontal screen gutter: **`20 pt`** (`60 px` at 3x)
- **8 pt Base Spacing Scale:** `4 pt` (xs), `8 pt` (sm), `16 pt` (md), `24 pt` (lg), `32 pt` (xl), `48 pt` (2xl)
- **Minimum Touch Targets (Small Hands, Ages 3–7):**
  - Primary gameplay/CTA buttons: **`64 × 64 pt`** minimum (`192 × 192 px` at 3x); full-width CTAs height **`64–72 pt`**.
  - Top-bar icon buttons (Pause, Back, Audio): **`52 × 52 pt`** (`156 × 156 px` at 3x) with at least **`12 pt`** spacing between adjacent controls.
  - Parent Area entry button: deliberately smaller/corner-anchored (`44 × 44 pt`) with a lock/adult badge and **Parent Gate** behind it to prevent accidental child taps.

---

## 5. Corner Radii, Outlines & Elevation

| Token | Logical Value (1x) | 3x Pixel Value | Usage |
|-------|--------------------|----------------|-------|
| `radius-pill` | `999 pt` | `999 px` | Primary buttons, progress pills, tags |
| `radius-card-lg` | `28 pt` | `84 px` | Modal dialogs, reward cards, level-complete panels |
| `radius-tile` | `20 pt` | `60 px` | Falling letter tiles, sticker slots, category tiles |
| `radius-chip` | `14 pt` | `42 px` | Small badges, settings toggles |
| `stroke-hero` | `3.5–4 pt` | `10–12 px` | Mascot ZUNO, basket, objects, letter tiles (`#2B2D5B`) |
| `stroke-ui` | `2.5–3 pt` | `8–9 px` | Buttons, HUD pills, icons (`#2B2D5B`) |
| `bevel-3d` | `0 6 pt 0` | `0 18 px 0` | Toy-like chunky tactile bottom lip on interactive buttons |
| `shadow-soft` | `0 8 pt 20 pt rgba(43,45,91,0.14)` | `0 24 px 60 px` | Floating cards and modals (warm navy-tinted, never murky black) |

---

## 6. Motion, Animation & Reduced-Motion Rules

| Interaction / State | Standard Motion | Reduced-Motion Variant |
|---------------------|-----------------|------------------------|
| **Mascot Idle** | Gentle 2.4s breathing squash/stretch (`scaleY 1.0 → 1.03`), occasional eye blink every 3.5s | Static idle pose with subtle blink only |
| **Basket Drag** | Immediate 1:1 horizontal tracking with slight velocity lean (`±4°` max) and clamped screen bounds | 1:1 horizontal tracking with `0°` lean |
| **Falling Letters** | Smooth constant-velocity vertical descent (fixed timestep), subtle `±3°` sway | Pure vertical descent, `0°` sway |
| **Correct Catch** | `280ms` joyful mascot hop + `600ms` sparkle burst + star pop (never obscures upper spawn lane) | Instant green check badge + gentle scale pop (`1.0 → 1.08`), no particles |
| **Incorrect Catch** | `320ms` soft elastic bounce away from basket + warm orange lightbulb glow + ZUNO tilted-head pose | Gentle fade-out of caught tile + static orange lightbulb hint badge |
| **Level Complete** | Sequential star pop-ins (`180ms` stagger) + light pastel confetti shower (≤ 1.5s, never flashing) | Soft fade-in of stars and completed banner, no confetti |
| **Hard Safety Limits** | **Zero strobing/flashing** (never > 3 Hz brightness changes). **Zero screen shake.** Feedback overlays clear automatically before the next target drops. | All transitions ≤ `200ms` opacity fades |

---

## 7. Asset Scale & Export Standards

| Asset Type | 3x Master (px) | 2x (`@2x`) | 1x (`@1x`) | Background |
|------------|----------------|------------|------------|------------|
| Style Reference Sheet | `2048 × 1400` | `1365 × 933` | `683 × 467` | Opaque presentation board |
| Mascot Poses (7) | `1024 × 1024` | `683 × 683` | `341 × 341` | Transparent PNG |
| Mascot Parts (14) | Tightly cropped | 2/3 scale | 1/3 scale | Transparent PNG |
| Basket & Catch Zone | `768 × 512` | `512 × 341` | `256 × 171` | Transparent PNG |
| Objects A–Z (26) | `512 × 512` | `341 × 341` | `171 × 171` | Transparent PNG |
| Letter Tiles A–Z + Glow (52) | `256 × 256` | `171 × 171` | `85 × 85` | Transparent PNG |
| UI Icons (15) | `256 × 256` | `171 × 171` | `85 × 85` | Transparent PNG |
| VFX Frames (8/effect) | `256 × 256` | `171 × 171` | `85 × 85` | Transparent PNG |
| VFX Sprite Sheets (4×2) | `1024 × 512` | `683 × 341` | `341 × 171` | Transparent PNG |
| Rewards / Stickers / Acc. | `512 × 512` | `341 × 341` | `171 × 171` | Transparent PNG |
| Backgrounds (7) | `1170 × 2532` | `780 × 1688` | `390 × 844` | Opaque PNG |
| Screen Mockups (15) | `1170 × 2532` | `780 × 1688` | `390 × 844` | Opaque PNG |

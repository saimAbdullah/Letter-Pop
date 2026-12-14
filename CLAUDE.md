# Letter POP

Small offline alphabet-learning game for kids aged 3–7. The child drags ZUNO's basket to catch the right falling letter. Design source of truth: `DesignPack/docs/` (screen-specs.md, design-system.md).

## Project
- Unity **6000.6** (Universal 2D / URP), mobile, **portrait only**.
- UI: uGUI + TextMeshPro. Canvas Scaler = Scale With Screen Size, reference **1080×1920**, match 0.5.
- Keep it small and simple: no singletons, no frameworks, no DI. Plain MonoBehaviours + small static helpers.

## Folders
- `Assets/Art/<Area>` – sprites (`Splash`, `UI`, `Mascot`, …)
- `Assets/Scenes` – scenes
- `Assets/Scripts/Core` – shared helpers (`SceneLoader`, `SafeAreaFitter`, …)
- `Assets/Scripts/<Feature>` – one folder per screen/feature (`Splash`, …)
- `Assets/Prefabs`, `Assets/Audio`
- `DesignPack/` – design reference only (outside Assets, never imported)

## Conventions
- Namespace `LetterPop` for all scripts. One class per file, file name = class name.
- Asset names: `lower_snake_case` with an area prefix, e.g. `splash_logo.png`, `ui_button_play.png`.
- Sprite import: Sprite (2D and UI), mip maps off, high-quality compression, Mesh Type Full Rect.
- UI text: TextMeshPro only.

## Scenes (Build Settings order)
0. `Splash` – logo, mascot, loading bar; preloads Home.
1. `Home`

## Rules
- Work only inside this project folder.
- Ask before adding or upgrading packages.
- Verify UI changes with the `unity` CLI: enter play mode, take a Game view screenshot, compare with the reference, and check the Console for errors.

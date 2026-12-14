# Letter POP — Complete Voice & Audio Script (en-US)

**Source of Truth:** Section 9 (Audio & Voice Direction) of the Product Design & Development Document.  
**Voice Direction:** Warm, cheerful, unhurried, clear fluent speaker suitable for ages 3–7. Enunciate letter names clearly (e.g., "A", not only phonics in MVP). **Never harsh, never rushing, never shaming.**  
**Audio Architecture Rules:**
- Independent toggles for **Music**, **Voice Prompts**, and **Sound Effects (SFX)** persisted locally between sessions.
- **Voice Priority Queue:** Voice prompts never overlap; new high-priority feedback cleanly interrupts or queues behind active speech.
- **Music Ducking:** Background music automatically ducks by `-10 dB` while any voice clip plays.

---

## 1. Global Prompts, Tutorial & Varied Feedback Lines

| Audio ID | Channel | Trigger | Script / Direction |
|----------|---------|---------|--------------------|
| `voice_welcome_home_en.mp3` | Voice | Home screen first load | "Hi! I'm Zuno! Tap Play to catch some letters!" |
| `voice_tutorial_intro_en.mp3` | Voice | Tutorial start (Level 01) | "Slide my basket left and right to catch the letter A for Apple!" |
| `voice_tutorial_nudge_en.mp3` | Voice | No drag after 6s in tutorial | "Try sliding your finger across the bottom to move my basket!" |
| `voice_praise_01_en.mp3` | Voice | Correct catch (varied) | "Amazing!" |
| `voice_praise_02_en.mp3` | Voice | Correct catch (varied) | "Yay! Wonderful!" |
| `voice_praise_03_en.mp3` | Voice | Correct catch (varied) | "Great job!" |
| `voice_praise_04_en.mp3` | Voice | Correct catch (varied) | "Super catch!" |
| `voice_praise_05_en.mp3` | Voice | Correct catch (varied) | "Hooray!" |
| `voice_praise_06_en.mp3` | Voice | Correct catch (varied) | "You did it!" |
| `voice_retry_01_en.mp3` | Voice | Incorrect catch (varied) | "Good try! Listen closely..." |
| `voice_retry_02_en.mp3` | Voice | Incorrect catch (varied) | "Almost! Let's look again..." |
| `voice_retry_03_en.mp3` | Voice | Incorrect catch (varied) | "Nice try! You've got this!" |
| `voice_level_complete_en.mp3` | Voice | Level Complete screen | "Woohoo! Level complete! You earned a new sticker!" |
| `voice_sticker_book_en.mp3` | Voice | Sticker Book open | "Look at all your awesome stickers!" |
| `voice_paused_en.mp3` | Voice | Pause overlay | "Taking a little break! Tap Resume whenever you're ready." |

---

## 2. Background Music & UI Sound Effects

| Asset Filename | Channel | Usage | Sound Design Notes |
|----------------|---------|-------|--------------------|
| `bgm_home_loop.wav` | Music | Home & Level Select | Gentle marimba + ukulele melody, 96 BPM, seamless loop, low volume |
| `bgm_game_sunny_loop.wav` | Music | Levels 1–10 (Meadow/Beach) | Cheerful soft glockenspiel + warm bass pluck, unobtrusive, ducks under voice |
| `bgm_game_magic_loop.wav` | Music | Levels 11–26 (Sunset/Forest/Night) | Dreamy celesta + soft pizzicato strings, calm cozy tempo |
| `sfx_ui_tap.wav` | SFX | Button taps | Soft wooden bubble pop (120 ms), never sharp |
| `sfx_basket_catch_good.wav` | SFX | Correct letter catch | Bright ascending 3-note marimba sparkle chime |
| `sfx_basket_catch_gentle.wav` | SFX | Incorrect letter catch | Soft playful rubbery boing (warm, friendly — **NO harsh buzzer!**) |
| `sfx_star_pop_01..03.wav` | SFX | Stars appearing on Level Complete | Ascending pitched bell chimes (C5 → E5 → G5) |
| `sfx_sticker_reveal.wav` | SFX | Sticker unlock | Magical twinkling shimmer flourish (650 ms) |

---

## 3. Complete A–Z Learning Voice Lines (26 Levels)

| Lv | Letter | Object | Letter Clip | Object Clip | Round Prompt | Correct Feedback | Gentle Incorrect Hint |
|----|--------|--------|-------------|-------------|--------------|------------------|-----------------------|
| 01 | **A** | Apple | `voice_letter_A_en.mp3` | `voice_object_apple_en.mp3` | "Catch the letter A for Apple." | "Amazing! A is for Apple." | "Good try! Look for A. A... Apple." |
| 02 | **B** | Ball | `voice_letter_B_en.mp3` | `voice_object_ball_en.mp3` | "Catch the letter B for Ball." | "Yay! Wonderful! B is for Ball." | "Good try! Look for B. B... Ball." |
| 03 | **C** | Cat | `voice_letter_C_en.mp3` | `voice_object_cat_en.mp3` | "Catch the letter C for Cat." | "Great job! C is for Cat." | "Good try! Look for C. C... Cat." |
| 04 | **D** | Dog | `voice_letter_D_en.mp3` | `voice_object_dog_en.mp3` | "Catch the letter D for Dog." | "Super catch! D is for Dog." | "Good try! Look for D. D... Dog." |
| 05 | **E** | Elephant | `voice_letter_E_en.mp3` | `voice_object_elephant_en.mp3` | "Catch the letter E for Elephant." | "Hooray! E is for Elephant." | "Good try! Look for E. E... Elephant." |
| 06 | **F** | Fish | `voice_letter_F_en.mp3` | `voice_object_fish_en.mp3` | "Catch the letter F for Fish." | "You did it! F is for Fish." | "Good try! Look for F. F... Fish." |
| 07 | **G** | Grapes | `voice_letter_G_en.mp3` | `voice_object_grapes_en.mp3` | "Catch the letter G for Grapes." | "Amazing! G is for Grapes." | "Good try! Look for G. G... Grapes." |
| 08 | **H** | Hat | `voice_letter_H_en.mp3` | `voice_object_hat_en.mp3` | "Catch the letter H for Hat." | "Yay! Wonderful! H is for Hat." | "Good try! Look for H. H... Hat." |
| 09 | **I** | Ice cream | `voice_letter_I_en.mp3` | `voice_object_ice_cream_en.mp3` | "Catch the letter I for Ice cream." | "Great job! I is for Ice cream." | "Good try! Look for I. I... Ice cream." |
| 10 | **J** | Jellyfish | `voice_letter_J_en.mp3` | `voice_object_jellyfish_en.mp3` | "Catch the letter J for Jellyfish." | "Super catch! J is for Jellyfish." | "Good try! Look for J. J... Jellyfish." |
| 11 | **K** | Kite | `voice_letter_K_en.mp3` | `voice_object_kite_en.mp3` | "Catch the letter K for Kite." | "Hooray! K is for Kite." | "Good try! Look for K. K... Kite." |
| 12 | **L** | Lion | `voice_letter_L_en.mp3` | `voice_object_lion_en.mp3` | "Catch the letter L for Lion." | "You did it! L is for Lion." | "Good try! Look for L. L... Lion." |
| 13 | **M** | Moon | `voice_letter_M_en.mp3` | `voice_object_moon_en.mp3` | "Catch the letter M for Moon." | "Amazing! M is for Moon." | "Good try! Look for M. M... Moon." |
| 14 | **N** | Nest | `voice_letter_N_en.mp3` | `voice_object_nest_en.mp3` | "Catch the letter N for Nest." | "Yay! Wonderful! N is for Nest." | "Good try! Look for N. N... Nest." |
| 15 | **O** | Orange | `voice_letter_O_en.mp3` | `voice_object_orange_en.mp3` | "Catch the letter O for Orange." | "Great job! O is for Orange." | "Good try! Look for O. O... Orange." |
| 16 | **P** | Penguin | `voice_letter_P_en.mp3` | `voice_object_penguin_en.mp3` | "Catch the letter P for Penguin." | "Super catch! P is for Penguin." | "Good try! Look for P. P... Penguin." |
| 17 | **Q** | Queen's crown | `voice_letter_Q_en.mp3` | `voice_object_queens_crown_en.mp3` | "Catch the letter Q for Queen's crown." | "Hooray! Q is for Queen's crown." | "Good try! Look for Q. Q... Queen's crown." |
| 18 | **R** | Rainbow | `voice_letter_R_en.mp3` | `voice_object_rainbow_en.mp3` | "Catch the letter R for Rainbow." | "You did it! R is for Rainbow." | "Good try! Look for R. R... Rainbow." |
| 19 | **S** | Sun | `voice_letter_S_en.mp3` | `voice_object_sun_en.mp3` | "Catch the letter S for Sun." | "Amazing! S is for Sun." | "Good try! Look for S. S... Sun." |
| 20 | **T** | Turtle | `voice_letter_T_en.mp3` | `voice_object_turtle_en.mp3` | "Catch the letter T for Turtle." | "Yay! Wonderful! T is for Turtle." | "Good try! Look for T. T... Turtle." |
| 21 | **U** | Umbrella | `voice_letter_U_en.mp3` | `voice_object_umbrella_en.mp3` | "Catch the letter U for Umbrella." | "Great job! U is for Umbrella." | "Good try! Look for U. U... Umbrella." |
| 22 | **V** | Van | `voice_letter_V_en.mp3` | `voice_object_van_en.mp3` | "Catch the letter V for Van." | "Super catch! V is for Van." | "Good try! Look for V. V... Van." |
| 23 | **W** | Watermelon | `voice_letter_W_en.mp3` | `voice_object_watermelon_en.mp3` | "Catch the letter W for Watermelon." | "Hooray! W is for Watermelon." | "Good try! Look for W. W... Watermelon." |
| 24 | **X** | Xylophone | `voice_letter_X_en.mp3` | `voice_object_xylophone_en.mp3` | "Catch the letter X for Xylophone." | "You did it! X is for Xylophone." | "Good try! Look for X. X... Xylophone." |
| 25 | **Y** | Yo-yo | `voice_letter_Y_en.mp3` | `voice_object_yo_yo_en.mp3` | "Catch the letter Y for Yo-yo." | "Amazing! Y is for Yo-yo." | "Good try! Look for Y. Y... Yo-yo." |
| 26 | **Z** | Zebra | `voice_letter_Z_en.mp3` | `voice_object_zebra_en.mp3` | "Catch the letter Z for Zebra." | "Yay! Wonderful! Z is for Zebra." | "Good try! Look for Z. Z... Zebra." |

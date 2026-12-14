# Mascot Rigging & Parts Manifest — ZUNO (Baby Dino)

**Mascot Name:** ZUNO (placeholder baby dinosaur, swappable via modular rig)  
**Full Pose Master Size:** `1024 × 1024 px` (3x transparent PNG)  
**Rigging Anchor Convention:** Pivot points are expressed in normalized coordinates `(px, py)` where `(0.0, 0.0)` is top-left and `(1.0, 1.0)` is bottom-right of each tightly cropped part PNG, plus the assembly offset `(offsetX, offsetY)` relative to the `1024 × 1024` master pose canvas (root pelvis anchor at `(512, 660)`).

---

## 1. Full Mascot Poses (`/assets/mascot/poses/3x/`)

| Filename | Dimensions (3x) | State / Gameplay Usage | Expression & Posture |
|----------|-----------------|------------------------|----------------------|
| `mascot_idle.png` | `1024 × 1024` | Home screen, `READY`, standing wait | Friendly smile, wide sparkling eyes, arms relaxed at sides, wagging tail |
| `mascot_move_left.png` | `1024 × 1024` | Dragging basket left | Slight lean left (`-7°`), eyes looking left, eager little stride, tail trailing right |
| `mascot_move_right.png` | `1024 × 1024` | Dragging basket right | Slight lean right (`+7°`), eyes looking right, eager little stride, tail trailing left |
| `mascot_catch.png` | `1024 × 1024` | Moment of catching a letter | Arms raised forward holding basket rim, excited open-smile mouth, bright alert eyes |
| `mascot_happy.png` | `1024 × 1024` | `CORRECT_FEEDBACK`, `LEVEL_COMPLETE` | Joyful little hop, happy arc eyes (`^ ^`), big open laugh, arms raised in celebration |
| `mascot_try_again.png` | `1024 × 1024` | `INCORRECT_FEEDBACK` (gentle hint) | Warm encouraging smile, slightly tilted head, one hand gently raised/pointing up toward target, zero sadness or frown |
| `mascot_sleepy.png` | `1024 × 1024` | `PAUSED` overlay, idle timeout | Cozy closed curved eyes, calm tiny smile, relaxed arms, soft resting posture |

---

## 2. Modular Rigging Parts (`/assets/mascot/parts/3x/`)

All parts are exported as **tightly cropped transparent PNGs** with identical `#2B2D5B` outline weight (`12 px` at 3x) so Unity 2D Animation / Spine / DragonBones can rig and swap individual facial states or costumes without clipping seams.

| Layer Order (Back → Front) | Part Filename | Master Canvas Assembly Pos `(x, y)` | Pivot (Normalized `0..1`) | Pivot Meaning | Unity Bone / Slot |
|----------------------------|---------------|-------------------------------------|---------------------------|---------------|-------------------|
| 1 | `zuno_tail.png` | `(240, 690)` | `(0.82, 0.58)` | Tail base attached to lower back | `Bone_Tail` |
| 2 | `zuno_back_spikes.png` | `(365, 325)` | `(0.75, 0.65)` | Upper neck/back ridge attachment | `Bone_Spine` |
| 3 | `zuno_leg_left.png` | `(425, 795)` | `(0.50, 0.18)` | Left hip joint | `Bone_Leg_L` |
| 4 | `zuno_leg_right.png` | `(595, 795)` | `(0.50, 0.18)` | Right hip joint | `Bone_Leg_R` |
| 5 | `zuno_body.png` | `(512, 650)` | `(0.50, 0.62)` | Root torso & cream belly center | `Bone_Root` |
| 6 | `zuno_arm_left.png` | `(335, 595)` | `(0.78, 0.25)` | Left shoulder joint | `Bone_Arm_L` |
| 7 | `zuno_arm_right.png` | `(690, 595)` | `(0.22, 0.25)` | Right shoulder joint | `Bone_Arm_R` |
| 8 | `zuno_head.png` | `(512, 370)` | `(0.50, 0.84)` | Neck base joint (allows head tilt) | `Bone_Head` |
| 9 | `zuno_eyes_open.png` | `(512, 345)` | `(0.50, 0.50)` | Eye line center (default open) | `Slot_Eyes` |
| 9 (alt) | `zuno_eyes_closed.png` | `(512, 345)` | `(0.50, 0.50)` | Blink / sleepy curved lids | `Slot_Eyes` |
| 9 (alt) | `zuno_eyes_happy.png` | `(512, 345)` | `(0.50, 0.50)` | Joyful upward-arc eyes (`^ ^`) | `Slot_Eyes` |
| 10 | `zuno_mouth_smile.png` | `(512, 438)` | `(0.50, 0.35)` | Default warm closed smile | `Slot_Mouth` |
| 10 (alt) | `zuno_mouth_open.png` | `(512, 444)` | `(0.50, 0.30)` | Joyful open laugh (celebration/catch) | `Slot_Mouth` |
| 10 (alt) | `zuno_mouth_oh.png` | `(512, 442)` | `(0.50, 0.50)` | Gentle curious "oh!" (try-again hint) | `Slot_Mouth` |

---

## 3. Swapping / Accessory Attachment Points

- **Hat / Crown Anchor (`Socket_HeadTop`):** `(512, 165)` on `Bone_Head` — attaches `acc_party_hat.png`, `acc_crown.png`, `acc_flower.png`.
- **Glasses Anchor (`Socket_Eyes`):** `(512, 345)` on `Bone_Head` — attaches `acc_star_glasses.png`.
- **Neck / Bow Anchor (`Socket_Neck`):** `(512, 515)` on `Bone_Root` — attaches `acc_bowtie.png`, `acc_cape.png` (cape renders behind `zuno_body` at Layer 0).
- **Basket Hold Socket (`Socket_Basket`):** Centered in front of `Bone_Root` at `(512, 650)` so ZUNO's hands (`Bone_Arm_L` / `Bone_Arm_R`) grip the basket rim cleanly during gameplay.

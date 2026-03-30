# Palette's UX Journal - BALSERS

## 2025-05-14 - Initial Setup
**Learning:** This Unity project uses a legacy UI system (UnityEngine.UI) and has some unconventional naming (e.g., 'helf' for 'health').
**Action:** Always verify script names and field names before editing to avoid breaking Unity references.

## 2025-05-14 - Smooth Health Bar Transitions
**Learning:** Direct `fillAmount` assignment can feel "choppy" during rapid health changes. Using `Mathf.Lerp` with `Time.unscaledDeltaTime` provides a smoother, more polished feel regardless of game speed.
**Action:** Implement `Mathf.Lerp` for all progress bars (health, ammo, XP) where immediate feedback isn't critically required to be instantaneous but rather smooth.

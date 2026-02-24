## 2026-02-24 - Smooth and Pulsing Resource HUD
**Learning:** For critical game resources like health and ammo, providing dynamic visual feedback enhances player awareness. Using `Mathf.Lerp` with `Time.unscaledDeltaTime` ensures smooth bar transitions that are independent of game time-scale (e.g., during slow-motion). Combining this with `Color.Lerp` and `Mathf.PingPong` using `Time.unscaledTime` creates a consistent pulsing alert for low-resource states that remains visible even when the game is paused.

**Action:** Implement smooth interpolation for `fillAmount` on UI Images and use color pulsing for low-threshold alerts. Always cache original colors in `Start()` to ensure consistent restoration.

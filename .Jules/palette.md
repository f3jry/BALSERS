## 2025-05-14 - Low Health Visual Feedback
**Learning:** Implementing pulsing visual alerts for low resources (like health or ammo) significantly improves player awareness without cluttering the HUD. Using `Time.unscaledTime` ensures the alert remains consistent even during game pauses or time-scale effects.
**Action:** Use `Mathf.PingPong` with `Time.unscaledTime` to create consistent pulsing alerts for critical player resources. Cache original component colors in `Start()` to ensure correct restoration.

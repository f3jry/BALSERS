## 2025-05-14 - Pulsing low-health alert
**Learning:** Implementing pulsing visual alerts for low resources (like health) significantly improves player awareness without cluttering the HUD. Using `Time.unscaledTime` ensures the alert remains consistent even if the game's time scale is adjusted.
**Action:** Always cache the original color of UI elements before starting animations to ensure they can be restored correctly.

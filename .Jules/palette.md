# Palette's UX Journal

## 2026-05-03 - Pulsing Low-Resource Alerts
**Learning:** Implementing pulsing visual alerts for low resources (like health) significantly improves player awareness during intense gameplay without requiring them to read exact numbers. Using `Time.unscaledTime` ensures the alert frequency remains consistent even if the game's time scale is slowed down or paused.
**Action:** Apply pulsing animations to critical HUD elements when they reach a threshold (e.g., 25%) to provide clear, non-verbal feedback.

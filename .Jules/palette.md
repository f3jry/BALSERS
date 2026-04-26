## 2025-05-14 - Pulsing Low Health Alert
**Learning:** Implementing pulsing visual alerts for low resources (like health or ammo) significantly improves player awareness without cluttering the HUD. Using `Time.unscaledTime` ensures the alert remains consistent even during game pauses or time-scale effects.
**Action:** Use `Color.Lerp` and `Mathf.PingPong` for smooth pulsing effects, and always cache the original color in `Start()` for reliable restoration.

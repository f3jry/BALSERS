## 2025-05-14 - Pulsing resource alerts for critical states
**Learning:** Implementing pulsing visual alerts for low resources (like health or ammo) significantly improves player awareness of critical states without cluttering the HUD. Using `Time.unscaledTime` for these animations ensures they remain consistent and noticeable even if the game simulation slows down or pauses.
**Action:** Use `Mathf.PingPong` and `Color.Lerp` with `Time.unscaledTime` to provide smooth, time-independent visual feedback for critical resource thresholds.

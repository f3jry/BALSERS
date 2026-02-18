## 2025-05-15 - Low Resource Pulsing Alerts
**Learning:** Implementing pulsing visual alerts for low resources (like health or ammo) using `Color.Lerp` and `Mathf.PingPong` with `Time.unscaledTime` ensures that critical feedback remains visible and active even when the game is paused or using slow-motion effects.
**Action:** Always use unscaled time for UI animations and feedback to maintain responsiveness across all game states.

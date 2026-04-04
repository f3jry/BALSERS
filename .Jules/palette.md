## 2025-05-14 - Resource HUD Visual Feedback Pattern
**Learning:** In games with time-scale mechanics (pausing, slow-motion), HUD alerts and pulsing animations must use `Time.unscaledTime` to ensure the feedback remains consistent and visible to the player regardless of the game's simulation speed. Additionally, always cache the original UI component color in `Start()` to allow for smooth restoration after the alert state ends.
**Action:** Use `Mathf.PingPong(Time.unscaledTime * speed, 1f)` with `Color.Lerp(originalColor, alertColor, t)` for pulsing resource alerts.

## 2025-05-14 - Pulsing Resource Alerts
**Learning:** In fast-paced games, simple progress bars might be overlooked when resources are low. Pulsing the bar color using `Mathf.PingPong` and `Color.Lerp` with `Time.unscaledTime` provides a clear, high-contrast visual alert that remains consistent even during time-scale shifts (e.g., slow motion or pause).

**Action:** Use a 25% threshold for critical resource alerts and ensure the animation is independent of the game's time scale for better accessibility.

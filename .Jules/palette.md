## 2025-05-14 - Resource Alert Pulsing Pattern
**Learning:** Implementing pulsing visual alerts for low resources (health/ammo) using `Color.Lerp` and `Mathf.PingPong` with `Time.unscaledTime` provides clear, immediate feedback that remains consistent even during time-scale changes (slow-mo/pause).
**Action:** Use `Time.unscaledTime` for all UI-related animations to ensure they remain responsive and fluid regardless of game state. Cache original component colors in `Start()` to allow for clean restoration.

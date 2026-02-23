## 2025-05-15 - Robust Pulsing UI Alerts in Unity
**Learning:** For game UI, using `Mathf.PingPong` with `Time.unscaledTime` ensures that critical alerts (like low health pulsing) remain visible even during hit-stop or paused states. Caching the `originalColor` of UI components in `Start()` is essential to ensure they return to their intended design state when the alert condition ends.
**Action:** Always cache default UI properties (colors, scales) in `Start()` and use `unscaled` time for critical feedback animations to ensure UX consistency across all game states.

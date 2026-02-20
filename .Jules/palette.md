## 2025-05-15 - Unity UI Polish and Feedback
**Learning:** Using `Time.unscaledDeltaTime` and `Time.unscaledTime` for Unity UI transitions (like `Mathf.Lerp` for fill amounts) ensures a smooth experience regardless of the game's time scale. Pulsing alerts for low resources (using `Mathf.PingPong` and `Color.Lerp`) provide critical accessibility cues that simple static text lacks. `Mathf.CeilToInt` is preferred for health display to ensure 0 is only shown upon death.
**Action:** Always prefer unscaled time for UI animations and implement pulsing alerts for critical low-resource states.

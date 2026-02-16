## 2026-02-16 - Resource Bar Smoothing and Pulsing
**Learning:** Instant state changes in resource bars (Health, Ammo) can feel jarring and fail to provide urgency. Pulsing visual alerts for low resources provide a critical non-textual cue that improves accessibility and gameplay awareness without requiring direct reading of numeric values.
**Action:** Use Mathf.Lerp with Time.unscaledDeltaTime for smooth bar transitions and Mathf.PingPong for low-resource alerts in this design system.

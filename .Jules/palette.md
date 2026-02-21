## 2025-05-22 - Visual Health Alerts in Unity
**Learning:** Low health feedback is most effective when it combines numerical clarity (using `Mathf.CeilToInt`) with pulsing visual alerts that remain active during game pauses or slow-motion (using `Time.unscaledTime`).
**Action:** Always cache original UI colors in `Start()` for safe restoration and use `Mathf.PingPong` for smooth, looping animations.

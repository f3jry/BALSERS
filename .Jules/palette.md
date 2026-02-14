## 2025-05-14 - Progress Bar Smoothness and Low-Resource Alerts
**Learning:** In fast-paced games, instant changes to health and ammo bars can be jarring and easy to miss. Using smooth transitions (lerping) and pulsing color alerts for low resources significantly improves the "feel" and accessibility of the UI.
**Action:** Use `Mathf.Lerp` with `Time.unscaledDeltaTime` for all progress bars. Implement pulsing alerts using `Mathf.PingPong` and `Color.Lerp` when resources drop below critical thresholds (e.g., 25-30%).

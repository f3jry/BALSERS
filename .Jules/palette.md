## 2026-04-21 - Pulsing low health alert
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize `Time.unscaledTime` or `Time.unscaledDeltaTime` to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Implement pulsing visual alerts for low resources using `Color.Lerp` and `Mathf.PingPong` with unscaled time to ensure alerts remain visible during game pauses or time-scale changes.

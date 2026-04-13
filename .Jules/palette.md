## 2026-04-13 - [Visual Dilation Consistency]
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize `Time.unscaledTime` or `Time.unscaledDeltaTime` to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Use `Time.unscaledTime` for pulsing alerts and `Time.unscaledDeltaTime` for smooth UI transitions in games with dynamic time scales.

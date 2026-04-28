## 2025-05-14 - [Pulsing Health Alert]
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize `Time.unscaledTime` or `Time.unscaledDeltaTime` to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Always prefer unscaled time for UI-related animations and feedback loops to ensure they remain responsive and consistent across different game states.

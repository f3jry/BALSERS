## 2025-05-14 - Low Health Pulsing Alert
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Use 'Time.unscaledTime' for UI pulsing effects and 'Time.unscaledDeltaTime' for smooth transitions in HUD elements to avoid dependency on global time scaling.

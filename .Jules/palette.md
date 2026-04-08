## 2025-05-14 - Pulsing Resource Alerts
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Use 'Time.unscaledTime' for UI pulsing effects and ensure original component states (like color) are cached in 'Start()' for reliable restoration.

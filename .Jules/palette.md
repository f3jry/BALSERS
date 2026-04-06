## 2025-05-15 - Time-Independent UI Alerts
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Use 'Time.unscaledTime' for all critical UI pulsing or flashing effects to ensure they remain functional during game pauses or time-scale changes.

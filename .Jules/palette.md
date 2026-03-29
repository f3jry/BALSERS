## 2025-05-14 - Time-Independent UI Feedback
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Always use unscaled time for UI lerping and pulsing effects to prevent "frozen" or sluggish UI feedback during slow-motion or paused gameplay.

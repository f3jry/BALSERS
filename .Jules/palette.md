## 2026-03-21 - Enhanced HUD Visual Feedback
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Always use unscaled time for UI pulsing effects and transitions in projects with variable time scales.

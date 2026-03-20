# Palette's UX Journal

## 2025-05-15 - Initializing UX Enhancements
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Always use 'Time.unscaledTime' for UI pulsing effects to provide consistent feedback even when the game is slowed down.

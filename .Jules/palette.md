## 2025-05-14 - Low Health Pulsing Feedback
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Use 'Time.unscaledTime' for UI-related animations like pulsing alerts or progress bar transitions to ensure they remain responsive during pauses or slow-motion events.

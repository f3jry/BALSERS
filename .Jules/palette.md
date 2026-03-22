## 2025-05-15 - HUD Alerts and Time Dilation
**Learning:** In games featuring time-dilation or pause mechanics (like 'BALSERS' which uses TimeManager to scale time down during certain events), HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime'. This ensures that visual feedback frequency and responsiveness remain consistent for the player regardless of the current simulation speed.
**Action:** Use 'Time.unscaledTime' for all HUD pulsing effects and 'Time.unscaledDeltaTime' for UI transitions to maintain UX consistency during slow-motion or pause states.

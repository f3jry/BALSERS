## 2025-03-27 - HUD Animation in Time-Scale Sensitive Games
**Learning:** In games that feature time-dilation or pause mechanics (like slow-motion or pause menus), HUD animations and resource alerts should utilize `Time.unscaledTime` and `Time.unscaledDeltaTime`. This ensures that visual feedback frequency and transition smoothness remain consistent for the player regardless of the current simulation speed.
**Action:** Always prefer unscaled time for UI animations and alerts to maintain accessibility and visual consistency across all game states.

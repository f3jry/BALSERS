## 2025-05-14 - Resource Alert Frequency and Consistency
**Learning:** In games with time-dilation or pause mechanics, HUD animations and alerts (like low-health pulsing) should utilize `Time.unscaledTime` instead of `Time.time`. This ensures the alert frequency remains consistent and visible to the player regardless of the simulation speed or if the game is paused.
**Action:** Always use `Time.unscaledTime` or `Time.unscaledDeltaTime` for UI feedback loops and animations to maintain design intent across all game states.

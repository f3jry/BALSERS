## 2025-05-14 - Pulsing Visual Alerts for Game HUD
**Learning:** In games with time-dilation or pause mechanics, HUD animations like low-health alerts should use 'Time.unscaledTime' or 'Time.unscaledDeltaTime'. This ensures the visual feedback remains consistent and noticeable to the player even when the game world slows down or stops.
**Action:** Always use unscaled time for critical UI feedback loops in Unity to maintain accessibility across all game states.

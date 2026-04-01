## 2025-05-14 - Unscaled HUD Animations
**Learning:** In games with time-dilation or pause mechanics, HUD animations and alerts (like pulsing low-resource warnings) should use `Time.unscaledTime` instead of `Time.time`. This ensures that visual feedback remains consistent in frequency and visibility even when the game is paused or slowed down, preventing the UI from feeling "sluggish" or "frozen" when the player needs information most.
**Action:** Always use `Time.unscaledTime` or `Time.unscaledDeltaTime` for UI-layer effects that are independent of the game's simulation speed.

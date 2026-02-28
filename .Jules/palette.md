## 2025-05-14 - Using unscaledTime for UI Pulse Alerts
**Learning:** When implementing pulsing visual alerts (e.g., for low health or ammo), using `Time.unscaledTime` instead of `Time.time` ensures that the alerts remain visible and fluid even when the game is paused or the time scale is modified. This is critical for accessibility and ensuring players remain aware of their status during all game states.
**Action:** Always use `Time.unscaledTime` for UI-related animations and alerts that should remain active regardless of the game's time scale.

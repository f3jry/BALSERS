## 2025-05-14 - Low Resource HUD Feedback
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize `Time.unscaledTime` or `Time.unscaledDeltaTime` to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Use `Time.unscaledTime` for HUD-based lerping or ping-pong animations to ensure accessibility and clarity during slow-motion or paused states.

## 2025-05-14 - Numerical UI Sanitization
**Learning:** Raw gameplay variables (like health or ammo) can often fluctuate into confusing states (e.g., negative values or long decimals) due to rapid damage or scaling. Sanitizing these for UI display using `Mathf.CeilToInt` and `Mathf.Max(0, value)` provides a cleaner and more professional user experience.
**Action:** Always wrap HUD numerical displays in clamping and rounding logic to prevent "leaking" internal engine state to the player.

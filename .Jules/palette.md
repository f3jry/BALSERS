## 2025-05-15 - Pulsing Low Health Alert
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize `Time.unscaledTime` or `Time.unscaledDeltaTime` to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed. Additionally, using `Mathf.CeilToInt` for health display prevents the "0 HP but still alive" UX confusion.
**Action:** Use `Time.unscaledTime` for UI pulses and `Mathf.CeilToInt` for resource text rounding to improve clarity and responsiveness.

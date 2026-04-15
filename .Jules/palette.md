## 2025-05-14 - Pulsing Critical Alerts in Unity
**Learning:** Visual alerts (like low health pulses) should use `Time.unscaledTime` to remain consistent even when the game is paused or slowed down. Also, caching the original UI color in `Start()` is essential for clean restoration.
**Action:** Always use unscaled time for UI feedback animations and preserve initial component states for restoration.

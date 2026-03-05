## 2024-05-23 - Low Resource Pulsing Alerts
**Learning:** Using `Mathf.PingPong` with `Time.unscaledTime` provides a smooth, reliable pulsing effect for UI alerts that remains consistent even when the game is paused or time-scaled. Caching original colors in `Start()` is essential for clean restoration. Using `Mathf.CeilToInt` for health display prevents confusing "0 HP" states when the player is still alive.
**Action:** Implement similar pulsing feedback for other critical resources using a 25% threshold and appropriate color coding (e.g., red for health, yellow for ammo).

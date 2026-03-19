## 2025-03-19 - Pulsing Resource Alerts
**Learning:** For high-intensity games with time-dilation mechanics, static HUD elements can be easily overlooked. Implementing a pulsing color alert using `Mathf.PingPong` and `Time.unscaledTime` ensures that critical low-resource states (health/ammo < 25%) are noticed by the player regardless of the current game speed.
**Action:** Use `Time.unscaledTime` for HUD animations to maintain consistent feedback frequency during slow-motion or paused states.

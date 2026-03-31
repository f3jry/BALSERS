## 2025-05-15 - Improving HUD Resource Feedback
**Learning:** In games with time-dilation or pause mechanics, resource alerts (like health and ammo bars) should use 'Time.unscaledTime' or 'Time.unscaledDeltaTime' for visual pulsing effects to remain consistent regardless of the simulation speed. This ensures the player is always aware of critical resource levels.
**Action:** Use 'Mathf.PingPong(Time.unscaledTime * 2f, 1f)' to animate bar colors when resources fall below 25%.

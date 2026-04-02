## 2025-05-14 - Time-Agnostic HUD Alerts
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Use 'Time.unscaledTime' with 'Mathf.PingPong' or 'Mathf.Lerp' for critical UI alerts (like low health/ammo) so players receive consistent visual warnings during slow-motion or paused states.

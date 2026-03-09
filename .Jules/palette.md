## 2025-05-14 - [Pulsing Low-Resource Alerts]
**Learning:** Resource alerts (health/ammo) should use 'Time.unscaledTime' to ensure pulsing animations remain active during game pauses or time-scale shifts (e.g., slow-motion effects). Caching original colors in 'Start()' is essential for consistent restoration when resources are replenished.
**Action:** Always use 'Time.unscaledTime' for UI feedback animations and implement null checks on serialized UI components to prevent NullReferenceExceptions during runtime if elements are missing from the scene.

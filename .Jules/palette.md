## 2026-02-22 - Robust UI Resource Indicators
**Learning:** UI indicators for critical resources (health, ammo) should remain responsive and visible even during game pauses or time-scale shifts. Using `Time.unscaledDeltaTime` and `Time.unscaledTime` ensures smooth transitions and pulsing alerts are always active. Additionally, caching original UI properties in `Start()` prevents state drift when dynamic effects are applied.
**Action:** Always use unscaled time for UI-related animations and cache default states (like `Color`) to ensure reliable restoration of UI appearance.

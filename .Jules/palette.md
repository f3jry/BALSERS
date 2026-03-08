## 2025-05-14 - Resource Display and Alert Patterns
**Learning:** In games with floating-point health/ammo, displaying values with `Mathf.CeilToInt` prevents the confusing UX of showing "0" while the player is still alive or has a sliver of resource left. Additionally, using `Time.unscaledTime` for visual pulsing ensures alerts remain visible and smooth even during game pauses or slow-motion effects.
**Action:** Always use `Mathf.CeilToInt` and `Mathf.Max(0, ...)` for resource counters, and `Time.unscaledTime` for HUD animations.

## 2025-05-14 - Pulsing Resource Alerts
**Learning:** Resource bars (health/ammo) benefit from dynamic visual feedback like pulsing colors when reaching critical levels (below 25%). Using `Mathf.PingPong` with `Time.unscaledTime` ensures the alert remains smooth and visible regardless of the game's time scale or pause state.
**Action:** Implement unscaled pulsing alerts for low-resource indicators to improve player awareness without cluttering the HUD.

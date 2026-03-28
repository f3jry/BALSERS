## 2025-05-14 - Resource Pulsing and HUD Polish Pattern

**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize `Time.unscaledTime` or `Time.unscaledDeltaTime`. This ensures that visual feedback frequency and consistency are maintained for the player regardless of the simulation speed. Additionally, perform null checks on serialized UI components within `Update()` to avoid `NullReferenceException` errors if components are missing or disabled.

**Action:** Use `Time.unscaledTime` with `Mathf.PingPong` for pulsing effects. Always wrap UI property accesses in null checks and use `Mathf.CeilToInt(Mathf.Max(0, value))` for cleaner resource value displays.

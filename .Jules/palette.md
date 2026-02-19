## 2026-02-19 - Pulsing Resource Alerts
**Learning:** In fast-paced games, static UI elements can be easily overlooked. Pulsing visual alerts for low resources (health, ammo) using `Mathf.PingPong` and `Color.Lerp` provide a clear, non-verbal critical state indicator that grabs attention without being intrusive.
**Action:** Implement pulsing alerts when health/ammo falls below 30%, using `Time.unscaledTime` to ensure the alert remains visible even if the game is paused or slowed.

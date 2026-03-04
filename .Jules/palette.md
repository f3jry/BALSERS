## 2025-05-14 - Pulsing Resource Alerts
**Learning:** In Unity UI, visual alerts like pulsing bars provide immediate peripheral feedback for critical states (low health/ammo). Using `Time.unscaledTime` ensures these alerts remain functional even if the game is paused or time-scaled, while caching the original color in `Start()` is essential for maintaining design consistency when the alert state ends.
**Action:** Use `Color.Lerp`, `Mathf.PingPong`, and `Time.unscaledTime` for resource alerts, and always cache the original component color to ensure a clean restoration.

## 2025-05-15 - Pulsing Resource Alerts
**Learning:** For critical game state feedback (like low health/ammo), a simple pulsing animation is highly effective for drawing player attention without cluttering the UI. Using `Mathf.PingPong` with `Time.unscaledTime` ensures the alert remains visible and smooth even if the game is paused or the time scale is modified (e.g., bullet time).
**Action:** Implement pulsing alerts for resource levels below 25% using `Color.Lerp` and `Time.unscaledTime` for consistent visual feedback across all game states.

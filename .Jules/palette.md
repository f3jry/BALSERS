## 2024-05-22 - Smooth Resource Feedback & Alerts
**Learning:** Using `Mathf.Lerp` with `Time.unscaledDeltaTime` for progress bars and `Mathf.PingPong` for low-resource alerts provides immediate, high-quality feedback that persists even when the game is paused or slowed down.
**Action:** Always implement smooth transitions for health and resource bars and add pulsing visual alerts for critical states (health < 30%) to enhance accessibility and player awareness.

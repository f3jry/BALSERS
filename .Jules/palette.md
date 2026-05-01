## 2025-05-14 - Pulsing Health Alert
**Learning:** Implementing a pulsing red visual alert for the health bar when health drops below a critical threshold (25%) significantly improves player awareness of their state. Using `Time.unscaledTime` and `Mathf.PingPong` ensures the frequency of the pulse remains consistent regardless of game speed or pause state.
**Action:** Use pulsing alerts for critical resources (health, ammo, oxygen) with frequency-based feedback to improve accessibility and gameplay awareness.

## 2025-05-14 - Pulsing Resource Alerts
**Learning:** For critical game resources like health and ammo, providing a non-verbal visual cue such as a pulsing color alert (using Color.Lerp and Mathf.PingPong) significantly improves player awareness without cluttering the HUD. Using Time.unscaledTime ensures the animation remains smooth regardless of the game's time scale (e.g., during slow-motion or pause).
**Action:** Implement pulsing alerts for resource bars when they drop below 25% fillAmount, caching the original color in Start() to ensure consistent restoration.

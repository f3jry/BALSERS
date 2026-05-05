
## 2025-05-14 - Pulsing resource alerts
**Learning:** Implementing pulsing visual alerts for low resources (like health or ammo) significantly improves player awareness without cluttering the HUD. Using 'Time.unscaledTime' ensures the alert remains consistent even during game pauses or time-scale effects.
**Action:** Use Color.Lerp and Mathf.PingPong with Time.unscaledTime for resource-based visual alerts in gameplay UIs.

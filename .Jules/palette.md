## 2025-05-14 - Pulsing Resource Alerts
**Learning:** Implementing pulsing visual alerts for low resources (like health or ammo) significantly improves player awareness without cluttering the HUD. Using 'Time.unscaledTime' ensures the alert remains consistent even during game pauses or time-scale effects.
**Action:** Use 'Color.Lerp' with 'Mathf.PingPong' and 'Time.unscaledTime' for resource-level warnings to provide intuitive, non-numerical feedback.

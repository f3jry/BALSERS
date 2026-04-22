## 2025-05-14 - Pulsing Low Resource Alerts

**Learning:** Implementing a pulsing visual alert for low resources (like health or ammo) significantly improves player awareness without cluttering the HUD. Using `Time.unscaledTime` ensures the alert remains consistent even during game pauses or time-scale effects, which is critical for accessibility in games with time-dilation mechanics.

**Action:** When a resource level drops below 25%, use `Color.Lerp` with `Mathf.PingPong` and `Time.unscaledTime` to create a pulsing effect on the corresponding UI element.

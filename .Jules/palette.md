# Palette Journal - UX & Accessibility Learnings

This journal contains critical UX and accessibility learnings for the "Kill more!" project.

## 2025-05-22 - [Pulsing Low Resource Alerts]
**Learning:** Implementing pulsing visual alerts for low resources (like ammo) using `Color.Lerp` and `Mathf.PingPong` with `Time.unscaledTime` provides immediate, intuitive feedback to the player. Caching the original color in `Start()` ensures the UI returns to its intended state when the resource is replenished.
**Action:** Use this pattern for critical resource indicators to improve player awareness without cluttered UI text.

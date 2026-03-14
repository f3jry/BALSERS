## 2025-05-14 - Visual Feedback for Low Resources
**Learning:** Implementing pulsing visual alerts using `Color.Lerp` and `Mathf.PingPong` with `Time.unscaledTime` provides clear feedback that remains visible during game pauses or time-scale changes. Caching the original color ensures consistent restoration.
**Action:** Use this pattern for resource bars (health, ammo, energy) to improve player awareness of critical states.

## 2025-05-14 - UI Robustness and Data Polish
**Learning:** Legacy Unity projects often have loosely managed UI references and typo-heavy field names. Adding null checks prevents runtime crashes, and using `Mathf.CeilToInt` with `Mathf.Max(0, value)` ensures professional-looking integer displays that avoid confusing negative numbers.
**Action:** Always perform null checks on serialized UI components and format numeric displays to be user-friendly.

## 2025-05-14 - Pulsing resource alerts for low ammo
**Learning:** Implementing pulsing visual alerts for low resources (like health or ammo) significantly improves player awareness without cluttering the HUD. Using 'Time.unscaledTime' ensures the alert remains consistent even during game pauses or time-scale effects. Caching the original color in 'Start()' ensures we can safely revert the UI state.
**Action:** Always cache original UI colors when implementing dynamic color changes and use 'Time.unscaledTime' for HUD animations to maintain consistency across game states.

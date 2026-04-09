# Palette's Journal - BALSERS

## 2025-05-14 - Initial Exploration
**Learning:** The project is a Unity game with some UI/UX already in place, but with room for micro-improvements in feedback and accessibility.
**Action:** Initializing journal and starting exploration for the daily UX enhancement.

## 2025-05-14 - Low Health Visual Alert
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize `Time.unscaledTime` to ensure feedback frequency and visual consistency are maintained for the player regardless of simulation speed. Caching the `originalColor` of UI components in `Start()` is essential to ensure design consistency when the alert state ends.
**Action:** Implemented a pulsing red alert for the health bar using `Mathf.PingPong` and `Color.Lerp` when health falls below 25%.

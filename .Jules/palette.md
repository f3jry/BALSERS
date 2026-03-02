# Palette's UX Journal

## 2025-05-14 - Resource Bar Pulse
**Learning:** Adding a pulsing visual cue for low resources (health/ammo) using `Mathf.PingPong` and `Time.unscaledTime` provides a clear, non-intrusive alert that works even when the game is paused or slowed down. This is particularly useful in fast-paced games where players might not look directly at the HUD.
**Action:** Use `Time.unscaledTime` for UI-based feedback loops to ensure consistency regardless of game state.

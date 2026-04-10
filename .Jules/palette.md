## 2025-05-14 - Low Health Visual Feedback
**Learning:** In games with time-dilation or pause mechanics, HUD alerts (like pulsing low health indicators) should use 'Time.unscaledTime' to remain consistent and visible to the player regardless of simulation speed. Using 'Mathf.CeilToInt' for resource text (health/ammo) provides a cleaner UI by avoiding confusing float decimals while still accurately reflecting state.

**Action:** Always use 'Time.unscaledTime' for UI animations and 'Mathf.CeilToInt' for integer-based resource displays in future Unity UX tasks.

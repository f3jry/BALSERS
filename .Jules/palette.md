## 2025-05-14 - Pulsing Resource Alerts
**Learning:** Implementing pulsing visual alerts for low resources (like health or ammo) significantly improves player awareness without cognitive numerical load; using 'Time.unscaledTime' for these effects ensures consistent visual feedback regardless of time-scaling or pause mechanics.
**Action:** When implementing dynamic visual feedback like pulsing alerts, cache the original UI component color in 'Start()' to ensure correct restoration and maintain design consistency.

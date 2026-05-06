## 2026-05-03 - Pulsing resource alerts for critical states
**Learning:** Pulsing resource alerts (like the low-health red pulse in 'helf.cs') significantly improve player awareness of critical states without increasing cognitive load. Using 'Time.unscaledTime' for these effects is essential in games with time-dilation or pause mechanics to ensure consistent visual feedback frequency.
**Action:** Implement pulsing visual alerts for other critical resources (like low ammo or high heat) using 'Color.Lerp', 'Mathf.PingPong', and 'Time.unscaledTime'.

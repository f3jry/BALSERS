## 2025-05-14 - Pulsing Resource Alerts for HUD
**Learning:** In games featuring time-dilation or pause mechanics, HUD animations and alerts should utilize 'Time.unscaledTime' or 'Time.unscaledDeltaTime' to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Always use unscaled time for critical UI feedback like pulsing health/ammo alerts to ensure they remain noticeable during slow-motion or pause states.

## 2025-05-14 - Robust UI Data Presentation
**Learning:** Performing null checks on serialized UI components (Image, Text) before access and using 'Mathf.CeilToInt' or 'Mathf.Max(0, value)' prevents 'NullReferenceExceptions' and ensures confusing negative numbers or long decimals aren't shown during rapid resource changes.
**Action:** Implement defensive null checks and integer rounding/clamping for all HUD resource displays to maintain a polished and stable user interface.

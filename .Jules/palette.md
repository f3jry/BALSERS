# Palette Journal

## 2025-03-16 - Pulsing Low-Resource Alerts and Smooth HUD Bars
**Learning:** Players often miss static HUD values during intense gameplay. Dynamic visual cues like color pulsing (using Mathf.PingPong) and smooth value transitions (using Mathf.Lerp) provide immediate, intuitive feedback about critical resource levels (health/ammo) without requiring the player to read specific numbers.
**Action:** Implement smooth bar transitions (lerp fillAmount) and pulsing color alerts (Color.Lerp with PingPong) for any critical resource indicators that drop below 25%.

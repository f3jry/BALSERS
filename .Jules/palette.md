## 2025-05-14 - Pulsing visual alerts for low resources
**Learning:** For critical game state feedback like low health or ammo, a pulsing visual alert is more noticeable than a static bar. Using `Time.unscaledTime` instead of `Time.time` ensures the alert remains active and fluid even if the game's time scale is modified (e.g., during slow-motion effects or pauses).
**Action:** Implement pulsing alerts for resource bars when below 25% capacity using `Mathf.PingPong(Time.unscaledTime * speed, 1f)` and `Color.Lerp`. Always cache the original color in `Start()` to ensure correct restoration.

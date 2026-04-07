## 2025-05-14 - Pulsing resource alerts for low levels
**Learning:** In games with time-dilation or pause mechanics, HUD animations and alerts should utilize `Time.unscaledTime` or `Time.unscaledDeltaTime` to ensure feedback frequency and visual consistency are maintained for the player regardless of the simulation speed.
**Action:** Use `Time.unscaledTime` for `Mathf.PingPong` or `Mathf.Lerp` transitions in UI scripts to ensure smooth animations during pauses or slow-motion events.

## 2025-05-14 - Robust UI component handling
**Learning:** Unity UI references in scripts (like `Image` or `Text`) can be missing or destroyed. Rounding displayed values (e.g., using `Mathf.CeilToInt` for health) provides a cleaner interface and avoids "zero-health" confusion when small fractional values remain.
**Action:** Always perform null checks on serialized UI components before accessing properties like `fillAmount` or `text`. Use `Mathf.Max(0, value)` and rounding for resource counts to prevent showing confusing negative numbers or decimals.

## 2026-02-17 - Pulsing resource alerts
**Learning:** In fast-paced games, visual pulsing of resource bars (health, ammo) provides a more effective and intuitive warning than static color changes or simple progress bars, as the movement catches the player's peripheral vision.
**Action:** Use `Mathf.PingPong` and `Color.Lerp` with `Time.unscaledTime` to create resource alerts that remain visible even when the game is slowed down or paused.

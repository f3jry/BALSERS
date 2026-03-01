## 2025-05-14 - Pulsing Health Alerts
**Learning:** In fast-paced games like BALSERS, text-only health displays are easily missed. Pulsing the health bar color provides an immediate pre-attentive signal of danger. Using `Time.unscaledTime` is critical for ensuring these warnings are seen even if the game enters a "hit-stop" or slow-motion state.
**Action:** Always pair critical resource thresholds with visual animations (like pulsing or shaking) that use unscaled time to maintain visibility during game-feel effects.

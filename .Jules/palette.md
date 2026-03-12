## 2025-05-14 - [Pulsing Resource Alerts and Null Safety]
**Learning:** When implementing UI enhancements in Unity's `Update()` loop, it is crucial to perform null checks on serialized UI components (like `Image` or `Text`) *before* accessing any of their properties (including `fillAmount`). Accessing properties before a null check triggers a `NullReferenceException`, making subsequent null checks redundant and ineffective for crash prevention.
**Action:** Always wrap UI property assignments and logic inside a null check block for the component.
>>>>>>> REPLACE

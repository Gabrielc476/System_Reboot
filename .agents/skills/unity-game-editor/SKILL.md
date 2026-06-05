---
name: unity-game-editor
description: Enforce Unity 6 LTS C# coding guidelines, Clean Code principles, game loop optimization, and event-sourced infrastructure in the System reboot project.
risk: safe
source: local
date_added: '2026-06-02'
---

# unity-game-editor

## Use this skill when
- Writing or refactoring C# scripts for the **System reboot** project.
- Editing weapons, player mechanics, enemies, or event structures.
- Aligning gameplay updates with Clean Code, Object Pooling, and Event Sourcing patterns.

## Do not use this skill when
- Working outside the Unity 6 C# scope of the **System reboot** project.

---

## 1. Clean Code Standards (Uncle Bob)
* **Intention-Revealing Naming**: Use clear names representing intent (e.g., `elapsedTimeInSeconds`, not `t`).
* **Function Size**: Functions must do exactly one thing, be under 20 lines, and maintain a single level of abstraction.
* **No Side Effects**: Functions should not secretly modify global state.
* **Avoid Comments**: Explain logic through clear code structure and self-descriptive method signatures. Refactor bad code instead of commenting.
* **Null Safety**: Never return null or pass null. Use fallback states or object initialization to avoid `NullReferenceException`.

---

## 2. Unity 6 Game Loop & Physics Optimization
* **Fixed Timestep Rule**: Handle physics calculations and force manipulations in `FixedUpdate` using `Rigidbody2D.linearVelocity` (never use legacy velocity properties).
* **Frame Independence**: Always scale non-physics movement by `Time.deltaTime` in `Update`, and physics computations by `Time.fixedDeltaTime` if manual integration is required.
* **Caching**: Cache references to components (`GetComponent<T>()`, `Camera.main`) in `Awake` or `Start`. Avoid executing search calls in hot loops (`Update`).
* **Co-op Awareness**: Never assume a single player exists. Iterate through `GameManager.Instance.activePlayers` to select distance-based targets or apply status effects.

---

## 3. State Management & ScriptableObjects
* **Immutable ScriptableObjects**: Never write dynamic modifications to `ScriptableObject` assets (e.g., `WeaponData`, `PlayerData`, `EnemyData`). 
* **Memory Copy Pattern**: Clone asset variables into local class variables on initialization (e.g., `currentDamage = data.damage;`) and modify only these local variables.
* **Memory Cleanup**: Destroy temporary game objects (like slashes, hitboxes, and project objects) after their duration to prevent leaks.

---

## 4. Event Store & Event-Sourced Architecture (Unity Context)
* **Immutable Events**: Model state changes (such as XP gain, Level Ups, taking damage, and weapon unlocks) as immutable historical facts.
* **Game Event Stream Schema**: When creating event logs, record:
  - `StreamID`: Aggregate stream (e.g., `Player-{playerID}`, `Match-{matchID}`).
  - `EventType`: The type name (e.g., `DamageTaken`, `WeaponUpgraded`).
  - `EventData`: JSON-serializable structured data payload.
  - `Version`: Incremental stream sequence version.
  - `Timestamp`: Time of event occurrence.
* **Optimistic Concurrency Control**: Always validate stream version increments to prevent concurrent state calculation anomalies.

---

## 5. Invariants & Verification Checklist
Every code change must satisfy these constraints:

* [ ] **Armas**: Cooldown local `currentCooldown` is capped at a minimum of `0.1f` to prevent thread or rendering freezes.
* [ ] **Registro**: Players register in `OnEnable` and unregister in `OnDisable` inside `GameManager` and `CameraTargetManager`.
* [ ] **Hitbox**: Hitboxes and projectiles must keep a `HashSet<Collider2D> alreadyHitEnemies` list to ensure targets are hit only once per swing/shot.
* [ ] **Pooling**: High-frequency entities (enemies, bullets, XP gems) must utilize `UnityEngine.Pool.ObjectPool` instead of basic instantiation/destruction.

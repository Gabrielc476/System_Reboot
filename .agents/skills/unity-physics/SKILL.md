---
name: unity-physics
description: Guidelines for Unity 6 LTS physics, detailing Rigidbody2D/3D linearVelocity, solver types, continuous collision detection (CCD), and collider optimization.
risk: safe
source: local
date_added: '2026-06-02'
---

# unity-physics

## Use this skill when
- Implementing or refactoring physics-based mechanics, movement, or forces using Rigidbodies and Colliders.
- Configuring collision detection settings, layer collision matrices, or physics query optimizations.
- Resolving tunneling issues (objects passing through walls) or performance issues caused by static collider recalculation.

## Do not use this skill when
- Working on non-physics gameplay features (e.g. database querying, localizing text, UI styling).

---

## 1. Modern Unity 6 Physics API Standards
* **Linear Velocity Renaming**: Always use **`linearVelocity`** (for Rigidbody and Rigidbody2D) instead of the deprecated `velocity` property.
  ```csharp
  // Correct Unity 6 usage:
  rb.linearVelocity = movementVector * speed;
  ```
* **Solver Selection**:
  * **Direct Solver**: Use for systems requiring high stability (e.g., long joint sequences, chains, high mass and stiffness ratios).
  * **Iterative Solver (Default)**: Preferred for general game movement and basic collisions to save CPU resources.
* **Efficient Collider Manipulation**:
  * **`Collider.BakeTransform()`**: Use this function for efficient runtime scaling or transformations of colliders without rebuilding the entire object.
  * **`CompoundCollider.Update()`**: Use to dynamically modify compound collider shapes instead of destroying and recreating child nodes.

---

## 2. Collision & Physics Query Optimization
* **Tunneling & Continuous Collision Detection (CCD)**:
  * For fast-moving objects (such as bullets, projectiles, and high-speed enemies like Kamikaze), always set the Rigidbody's `collisionDetectionMode` to **`CollisionDetectionMode2D.Continuous`** (or `CollisionDetectionMode.Continuous` for 3D) to prevent objects from tunneling through walls/obstacles.
* **Avoiding GC Allocations in Queries**:
  * Never use allocation-heavy physics queries like `Physics2D.OverlapCircleAll` or `Physics.OverlapSphere` in hot loops (`Update`/`FixedUpdate`).
  * Always use non-allocating alternatives like **`Physics2D.OverlapCircleNonAlloc`** or **`Physics2D.OverlapCircle`** with a pre-allocated results array and `ContactFilter2D`.
* **Rigidbody on Moving Objects**:
  * Every collider that moves must have a Rigidbody (or Rigidbody2D) component attached. Moving static colliders (colliders without a Rigidbody) causes Unity to rebuild the entire static collision tree, causing massive CPU spikes. Set moving utility colliders to **Kinematic** if they shouldn't react to forces.

---

## 3. Physics Timestep & Interpolation
* **Fixed Timestep Constraint**: All physics modifications (such as `AddForce`, `linearVelocity` alterations, or torque) must execute inside **`FixedUpdate`** using `Time.fixedDeltaTime`.
* **Rigidbody Interpolation**: Enable **Interpolation** (`Interpolate` mode) on the Player's Rigidbody to ensure physics-controlled movement renders smoothly on displays running at high or variable framerates.

---

## 4. Physics Audit Checklist
Prior to finalizing physics changes, verify:

* [ ] **LinearVelocity**: All references to deprecated `velocity` properties are replaced by `linearVelocity`.
* [ ] **CCD**: Projectiles and fast enemies use `Continuous` collision detection.
* [ ] **No-Alloc Queries**: All raycasts, circle casts, and overlaps in loops use pre-allocated buffers (e.g., `Collider2D[] results`).
* [ ] **Interpolation**: Active player-controlled bodies have Rigidbody interpolation enabled.

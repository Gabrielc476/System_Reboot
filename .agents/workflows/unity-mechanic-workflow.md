---
name: unity-mechanic-workflow
description: Workflow orchestration skill to design, implement, and verify new gameplay mechanics in the System reboot project, enforcing grill-me interviews and context updates.
risk: safe
source: local
date_added: '2026-06-02'
---

# unity-mechanic-workflow

## Use this skill when
- Asked to create, build, or implement a new gameplay mechanic (e.g., new weapons, enemies, power-ups, state systems).
- Starting a multi-phase feature development in the **System reboot** project.

## Do not use this skill when
- Performing simple bugfixes, documentation tweaks, or working on unrelated systems.

---

## Dependencies
This workflow coordinates several specialized local skills. Ensure the following skills are loaded before execution:
- `unity-game-editor`: For C# coding and project guidelines.
- `unity-physics`: For physics calculations, continuous collision detection, and collider optimization.
- `unity-animator`: For animator controllers, layers, and animation clip adjustments.
- `clean-code`: For applying Uncle Bob's Clean Code principles.

---

## Workflow Steps

### Step 1: Design Alignment Interview (`/grill-me` or interactive chat)
* **Rule**: You **MUST** run a `/grill-me` session or an interactive design interview before modifying any files.
* Walk down the design tree for:
  1. Trigger inputs (Input Action configurations).
  2. Physics interactions (Force, velocity, Rigidbody interpolation).
  3. Visual assets (Sprites, prefabs).
  4. State changes & Event sourcing triggers.
* Propose recommended designs and wait for explicit user approval.

### Step 2: Read Project Context
* Load and inspect the latest **[ANTIGRAVITY.md](file:///c:/Users/Gabriel/System%20reboot/ANTIGRAVITY.md)** to understand the overall architecture, singleton instances (GameManager, ExperienceManager), and the active invariants of the project.

### Step 3: Implement Physics & Colliders (`unity-physics`)
* Implement Rigidbodies and Colliders using modern Unity 6 standards.
* Use `linearVelocity` instead ofdeprecated `velocity`.
* Set CCD (`CollisionDetectionMode2D.Continuous`) for fast entities.
* Perform queries using non-allocating alternatives (e.g., `Physics2D.OverlapCircleNonAlloc`).

### Step 4: Write Clean Code (`unity-game-editor`, `clean-code`)
* Write C# classes where functions are kept under 20 lines and follow the Single Responsibility Principle.
* Never mutate ScriptableObjects (`WeaponData`, etc.) dynamically; use local state copies.
* Cache parameters in Awake using `Animator.StringToHash`.
* Ensure every moving collider has a Kinematic Rigidbody.

### Step 5: Configure Animations (`unity-animator` & MCP)
* Set up state machines, blend trees, and layering.
* Use the MCP tool `Unity_AssetGeneration_CreateAnima_40e1a9ab` to create animator controllers and `Unity_AssetGeneration_EditAnimati_47017090` for stationary and looped clip edits.

### Step 6: Verify Invariants
* Run checklist verification (no null returns, no GC allocations in FixedUpdate, minimum cooldown is `0.1f`, players are registered in co-op target group).

### Step 7: Update Project Context (`ANTIGRAVITY.md`)
* **Mandatory**: Upon successful implementation and testing, edit the **[ANTIGRAVITY.md](file:///c:/Users/Gabriel/System%20reboot/ANTIGRAVITY.md)** file to document:
  - The new C# scripts added.
  - The new prefabs created.
  - Any new project-level invariants or requirements introduced.
* Highlight the changes to the user at the end of the execution block.

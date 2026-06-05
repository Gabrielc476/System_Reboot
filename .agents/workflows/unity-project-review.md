---
name: unity-project-review
description: Workflow orchestration skill to audit C# code quality, verify scene hierarchy, inspect console logs, and check performance/GC allocations in the System reboot project.
risk: safe
source: local
date_added: '2026-06-02'
---

# unity-project-review

## Use this skill when
- Executing a comprehensive review or audit of the Unity project.
- Checking codebase alignment with Clean Code, physics, and animation standards.
- Debugging gameplay bugs, memory overhead, or warnings in console logs.

## Do not use this skill when
- Building a new gameplay mechanic from scratch (use `/unity-mechanic-workflow` instead).

---

## Dependencies
This workflow coordinates several specialized local skills and MCP tools:
- **Skills**: `unity-game-editor`, `unity-physics`, `unity-animator`, `clean-code`, `game-development`.
- **MCP Tools**: `Unity_GetConsoleLogs`, `Unity_ManageScene`, `Unity_ManageGameObject`, `Unity_FindProjectAssets`.

---

## Workflow Steps

### Step 1: Design & Alignment Setup (`/grill-me`)
* Run an interactive `/grill-me` session with the user to specify if the review should focus on particular areas (e.g. debugging a specific weapon, fixing a performance leak, or preparing a new release).

### Step 2: C# Code Static Analysis
* Review scripts for compliance with **[clean-code](file:///c:/Users/Gabriel/System%20reboot/.agents/skills/unity-game-editor/SKILL.md)** and **[unity-game-editor](file:///c:/Users/Gabriel/System%20reboot/.agents/skills/unity-game-editor/SKILL.md)**:
  - Verify if C# functions are kept under 20 lines.
  - Verify parameter caching (`Animator.StringToHash`).
  - Verify ScriptableObjects are copied in memory instead of direct asset mutations.
* Note all issues without interrupting the workflow.

### Step 3: Scene & Asset Configuration Audit
* Inspect the active scene using the **`Unity_ManageScene`** tool (Action: `GetHierarchy`).
* Verify that:
  - GameObjects in the scene hierarchy are correctly configured.
  - Required component properties are assigned properly using **`Unity_ManageGameObject`**.
  - Essential assets (Prefabs, ScriptableObjects) exist in the correct folders.

### Step 4: Performance & GC Allocation Check
* Scan scripts for common performance bottlenecks:
  - Allocation-heavy queries (e.g. `Physics2D.OverlapCircleAll`) in hot loops (`Update`/`FixedUpdate`).
  - Missing Rigidbody components on moving colliders.
  - Proper scaling of time (`Time.deltaTime` in `Update`, `Time.fixedDeltaTime` in `FixedUpdate`).

### Step 5: Unity Console Log Audit
* Retrieve current console logs from the editor using the **`Unity_GetConsoleLogs`** tool.
* Inspect for:
  - Compile-time errors or runtime exceptions.
  - Warnings about missing references or performance issues.

### Step 6: Output Review Summary
* Compile and display a comprehensive report directly in the chat console (no files are written to disk). Include:
  - **Code Health Summary** (Clean Code, variable renaming issues).
  - **Scene & Asset Audit Results**.
  - **Performance bottlenecks found**.
  - **Critical logs or exceptions found**.
  - **Action Items** (A numbered checklist of recommendations to fix).

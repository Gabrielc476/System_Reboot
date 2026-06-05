---
name: unity-bugfix-workflow
description: Workflow orchestration skill to diagnose, reproduce, and resolve C# code, physics, animation, or asset configuration bugs in the System reboot project.
risk: safe
source: local
date_added: '2026-06-02'
---

# unity-bugfix-workflow

## Use this skill when
- Asked to fix a bug, error, stack trace, exception, or unexpected behavior in the project.
- Debugging animation stutters, physical collision errors, or performance issues.

## Do not use this skill when
- Implementing entirely new gameplay mechanics (use `/unity-mechanic-workflow` instead).

---

## Dependencies
This workflow coordinates several specialized local skills and MCP tools:
- **Skills**: `unity-game-editor`, `unity-physics`, `unity-animator`, `clean-code`.
- **MCP Tools**: `Unity_GetConsoleLogs`, `Unity_ManageScene`, `Unity_ManageGameObject`, `Unity_AssetGeneration_EditAnimati_47017090`.

---

## Workflow Steps

### Step 1: Gather Symptoms & Read Logs
* **Console Scan**: Execute the MCP tool **`Unity_GetConsoleLogs`** to retrieve the latest warnings, compile-time errors, and runtime exceptions.
* **Trace Analysis**: Analyze stack traces to isolate the scripts and exact line numbers causing the bug.

### Step 2: Diagnose Category & Plan Fix
Run a quick diagnostic to route the bug to the correct specialized sub-skills:

#### A) Code Bugs (`unity-game-editor`, `clean-code`)
* Locate the source code using the stack trace.
* Verify if the bug violates Clean Code guidelines (e.g. side effects, null references, or long functions).
* Keep functions under 20 lines when applying the fix.

#### B) Animation Bugs (`unity-animator` & MCP)
* Inspect transitions and variables in the Animator Controller.
* Check if script-based transitions use string parameters (refactor to cache them using `Animator.StringToHash`).
* Use the MCP tool `Unity_AssetGeneration_EditAnimati_47017090` (e.g. `MakeStationary` or `TrimToBestLoop`) to fix root motion or stuttering loops.

#### C) Physics & Collision Bugs (`unity-physics`)
* Check for Rigidbody2D and Collider2D configurations.
* Ensure all moving colliders have kinematic Rigidbodies.
* Verify if force or velocity manipulations use modern `linearVelocity` in `FixedUpdate`.
* If tunneling occurs, set `collisionDetectionMode` to `Continuous`.
* **Important**: If the bug involves layer-based collisions, instruct the user to adjust the collision matrix in the **Physics2D Project Settings** panel manually.

### Step 3: Implement & Edit Code
* Perform the code edits using the `replace_file_content` or `multi_replace_file_content` tools.
* Strictly enforce Clean Code invariants (null safety, descriptive naming, no redundant comments).

### Step 4: Verification & Manual Validation
* Run compile verification to check for compilation errors.
* Ask the user to run the game in their Unity Editor, execute the reproduction steps, and manually validate that the bug is resolved.

### Step 5: Sync Project Context (`ANTIGRAVITY.md`)
* If the fix alters any core state variables, class signatures, or invariants, update the **[ANTIGRAVITY.md](file:///c:/Users/Gabriel/System%20reboot/ANTIGRAVITY.md)** context file accordingly.

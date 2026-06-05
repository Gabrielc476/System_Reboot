---
name: unity-animator
description: Guidelines for managing, building, and optimizing Unity animations, animator controllers, and states in the System reboot project, integrating server MCP tools.
risk: safe
source: local
date_added: '2026-06-02'
---

# unity-animator

## Use this skill when
- Creating or editing Animator Controllers (`.controller`) and Animation Clips (`.anim`) in the project.
- Setting up locomotion blend trees, animation layering, or transition states.
- Optimizing CPU overhead associated with animator controllers and using MCP tools to generate/edit animations.

## Do not use this skill when
- Working on non-animation aspects of the game (e.g. physics scripts, databases, UI layouts).

---

## 1. Animation Best Practices & Industry Patterns
* **Locomotion Blend Trees**: Use 1D or 2D Blend Trees for character movement (Idle -> Walk -> Run) to ensure smooth interpolation and reduce the state count in the animator graph.
* **Layering & Sub-State Machines**: 
  * Use **Layers** (e.g., Locomotion Layer, Upper Body Layer) with **Avatar Masks** for overlapping actions (e.g., player running while swinging a sword).
  * Use **Sub-State Machines** to group complex animations like character deaths, hit reactions, or specific weapon classes to keep the main graph clean.
* **Hash-Based Parameters**: Never access Animator parameters by string keys (e.g., `animator.SetBool("isMoving", true)`). Cache the parameters as integer hashes in `Awake` using `Animator.StringToHash` to avoid CPU garbage collection and lookup overhead.
  ```csharp
  private static readonly int IsMovingHash = Animator.StringToHash("isMoving");
  // Usage: animator.SetBool(IsMovingHash, true);
  ```
* **Transitions Optimization**: Keep transition durations short (e.g., 0.1s to 0.2s for responsive 2D games). Check "Has Exit Time" only when the animation must complete (like a sword slash) before transitioning.

---

## 2. Integration with Server MCP Animation Tools
When creating or optimizing animation clips, utilize the following `unity-mcp` tools:

### A) Creating Animator Controllers
Use the MCP tool **`Unity_AssetGeneration_CreateAnima_40e1a9ab`** to scaffold an Animator Controller directly from a starting `.anim` asset.
* **Args**:
  - `animationClipPath`: Path to the existing `.anim` clip.
  - `savePath`: Path where the new `.controller` should be saved.
* **Action**: This automatically configures the animation clip as the default state in the new controller state machine.

### B) Modifying and Trimming Animation Clips
Use the MCP tool **`Unity_AssetGeneration_EditAnimati_47017090`** to process humanoid or repeating animations.
* **Commands**:
  * `MakeStationary`: Removes root motion from the clip, making the animation stationary so that movement can be controlled directly via script (recommended for physics-heavy controls).
  * `TrimToBestLoop`: Finds the mathematically best looping range in a walk/run/idle cycle and trims the clip to fit that range, avoiding stutter.
* **Args**:
  - `inputAnimationClipPath`: Path to the `.anim` file.
  - `command`: Either `"MakeStationary"` or `"TrimToBestLoop"`.

---

## 3. Standard Animation Checklists
Before concluding any animation tasks:

* [ ] **Control**: Ensure character locomotion is controlled via code or blend trees, disabling Root Motion (`Apply Root Motion = false` on the Animator component) unless explicitly required.
* [ ] **Cache**: Ensure all script-based animator parameters are cached as static readonly hashes.
* [ ] **Transitions**: Verify there are no overlapping transitions or dead states (states that cannot transition back to locomotion).
* [ ] **Animator Culling**: Set Culling Mode to `Cull Update Transforms` or `Cull Completely` for off-screen enemies to save CPU resources.

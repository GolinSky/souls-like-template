---
title: Hot Path Protection
type: guide
domains:
  - performance
  - character
  - enemy
  - combat
status: current
authority: required
verified: 2026-12-15
updated: 2026-12-25
context_keys:
  - hot-paths
aliases:
  - Q7_CPU_Hot_Path_Protection
tags:
  - agent/context
  - vault/rules
---
# Hot Path Protection

Rules for changing code that runs every frame, every tick or every hit. Use it for refactors as well as features: a move or rename can still add allocations, reorder ticks or break a physics buffer. Method ported from the Empire at War "Q7 CPU Hot Path Protection" review on 2026-12-15; the inventory below is this project's own, read from source on that date.

## Summary

- **No jobs, Burst code, native containers, object pools or profiler markers exist today.** Per-frame cost is managed C#: ticks, `Update` loops, animator calls and physics queries.
- Physics queries already use non-allocating calls with preallocated buffers in movement, enemy navigation, elevators and interaction probes.
- Ticks are VContainer entry points; there is no declared order between entry points of the same phase ([[Knowledge/Architecture/VContainer Lifecycle]]).
- No benchmark or performance test exists. Every CPU claim needs a user capture.

## Inventory

A change that touches a unit or its contract surface applies the guard rails below.

| ID | Unit | Runs | Contract surface |
|---|---|---|---|
| H1 | `PlayerController` | `Tick`, `LateTick` | Input read and camera-relative translation; feeds `PlayerSessionCoordinator`. |
| H2 | `PlayerSessionCoordinator.PostTick` → `Character.Tick` → `CharacterActionStateMachine.Tick` | `PostTick` | Action gating and state order; runs after all `Tick` entry points of the scope. |
| H3 | `MovementComponent` ground probes | per movement step | `Physics.SphereCastNonAlloc` into `_groundProbeHits` (fixed capacity). |
| H4 | `AnimatorComponent` | `LateUpdate` + per-action calls | `CharacterAnimatorParameters` hashes; CrossFade by short state names ([[Knowledge/Guides/Animation/Animator Sub-State Machine Guide]]). |
| H5 | `EnemyService.Update` → `EnemyGroupCoordinator.Tick` | `Update` (MonoBehaviour) | Iterates every spawn group; passes `IGameplayClock.Now`. |
| H6 | `EnemyController.Tick` → `EnemyCombatGoal`, `EnemySearchGoal`, `EnemyPatrolGoal` | `Tick`, per enemy | Goal switch, death, dormant, ladder, defense recovery, motor and executor calls. Per-tick `TryGetComponent` lookups on the target. |
| H7 | `EnemyPerception` | per enemy tick | `Physics.Linecast` line-of-sight checks; `TryGetComponent<TargetingCommand>` on candidates. |
| H8 | `EnemyNavigationMotor.Tick` | per enemy tick | NavMesh steering; `Physics.SphereCastNonAlloc` ground probe into a fixed buffer. |
| H9 | `EnemyActionExecutor.Tick` | per enemy tick | Move phases driven by animator state behaviours. |
| H10 | `MeleeHitboxController` | `OnTriggerEnter` per contact | `HashSet<long>` of hit entity ids per swing; `TryGetComponent` on target and owner. |
| H11 | `InteractionController.Tick` | `Tick` | `SphereCastNonAlloc` + `OverlapSphereNonAlloc` into `_hitBuffer` / `_overlapBuffer`. |
| H12 | `ElevatorSystem` | `Tick` | `OverlapBoxNonAlloc` into `_riderColliderBuffer`. `ElevatorView` calls `Physics.SyncTransforms()`. |
| H13 | `LockOnUiController`, `EnemyHealthUiController` | `PostLateTick` | World-to-screen projection after the camera moves. |
| H14 | `PlayerHudUi`, `EnemyHealthBarUi`, `WeaponRuntime` | `Update` | Per-frame view refresh. |
| H15 | `AmbienceSystem`, `CharacterAudioComponent` | `Tick` | Audio state from movement and zone. |

## Guard Rails

1. **Classify the change.** Move or rename only, or behaviour change. Never both in one commit.
2. **Diff these before committing a change that touches a unit:**
   - New allocations on the per-frame path: `new List` / `Dictionary` / arrays, lambdas or closures, LINQ, string formatting, boxing, `foreach` over an interface-typed collection.
   - New `interface` calls or `event` invocations on a per-enemy or per-frame path.
   - Physics calls: still `NonAlloc` (or the `Physics.*` overload with a buffer), same buffer capacity constant, same layer mask from `LayerService` / `LayerData`.
   - New `GetComponent` / `TryGetComponent` / `Find*` calls inside a tick. Cache at spawn instead, or route through `IEntityLocator` ([[Knowledge/Architecture/Systems/Entity Locator System]]).
   - Phase changes: moving work between `Tick`, `PostTick`, `LateTick` and `PostLateTick`, or between an `Update` MonoBehaviour and an entry point.
   - New `Physics.SyncTransforms()` calls; each one forces a full transform sync.
3. **Run the related fixtures** (never the full suite unless asked; root `AGENTS.md` → Test Execution):

| Units | Fixtures |
|---|---|
| H2 | `CharacterActionStateMachineTests` (`Tests/CharacterRuntime`) |
| H3, H4 | `MovementComponentRollContractTests`, `AnimatorCallbackContractTests`, `AnimatorStateMachineInitializationTests` (`Editor/Tests/Animation`) |
| H5–H9 | `EnemyActionSelectorTests`, `EnemyPerceptionMemoryTests`, `EnemyTimingTests`, `EnemyGroupCoordinatorTests`, `EnemyExecutionModeTests`, `EnemyMultiHitActionTests` (`Tests/EnemyRuntime`) |
| H10 | `CombatDefenseModelTests` (`Editor/Tests`); critical and reaction tests in `Tests/EnemyRuntime` |
| H11 | `InteractionControllerProbeTests` (`Editor/Tests/Interaction`) |
| H13 | `TargetLockComponentTests` (`Editor/Tests/Targeting`), `EnemyHealthUiLifetimeTests` (`Editor/Tests/EnemyHealth`) |

4. **User checks (agents do not run Play Mode):** queue them in [[Work/User Acceptance Queue]].
   - Profiler capture of the same route before and after: CPU main-thread time, `PlayerLoop` breakdown, and GC allocated per frame, which must not rise for a change that touched a unit.
   - A crowd check: the largest enemy group in `DefaultLocation` engaged at once, compared before and after.

## Coverage Gaps

- **No performance baseline.** No benchmark, profiler marker or saved capture exists; [[History/Superseded/Plans/HDRP Optimization Verification and Execution]] closed without an accepted Development Player baseline, and none exists under URP.
- No test pins the order between `PostTick` (`PlayerSessionCoordinator`) and the UI `PostLateTick` controllers; it rests on VContainer phase order only.
- No fixture covers `EnemyService.Update`, `ElevatorSystem` rider overlap, `PlayerHudUi` or `WeaponRuntime` per-frame paths.

## Not Verified

- Measured cost of any unit: nothing was profiled for this note.
- Whether the per-tick `TryGetComponent` calls in H6, H7 and H10 cost enough to matter at the largest enemy group size.
- How many enemies tick at once in the shipped scenes.

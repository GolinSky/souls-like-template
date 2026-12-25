---
title: Character TODO Review
type: implementation-record
domains:
  - character
  - animation
  - combat
status: done
authority: historical
updated: 2026-09-22
source_commit: 4aceaa46811504dd0993a0d30227acd5cb8c3a2d
tags:
  - history/change
---

# Character TODO Review

## Implementation Record Contract

### Outcome

Reviewed [[History/Records/Character Clean Architecture Implementation]] and both commits `0bae6278` (character refactor) and `4aceaa46` (refactor and TODOs). The latest commit adds **52 TODO comments** across four character-related scripts. This record accounts for each comment, including adjacent comments about the same decision.

The user authorized clear TODO changes and explicitly requested no change where correctness could not be decided. The initial pass addressed 22 comments and left 30 unchanged. The explicit follow-up in [[History/Records/Combat Defense Model and Timers]] resolves another seven: **29 comments are addressed; 23 remain unchanged**, each with its own explanation below. Unresolved comments remain in source. The pre-existing hand-mode smoothing TODO is outside the original 52; its requested method exists as `UpdateHandModeLayerWeights`.

### Why

Execute the unambiguous cleanup and fixes without silently changing gameplay, authored data, cancellation, or component lifetime contracts. The historical architecture implementation is context, not permission to reopen its broader plans.

### Changed Files and Assets

Initial production scope: `Character.cs`, `AnimatorComponent.cs`, `CombatDefenseComponent.cs`, `EnemyActionExecutor.cs`, a vector conversion extension, and an animator parameter holder. The follow-up adds `CombatDefenseData`, `CombatDefenseModel`, explicit-clock timer construction, and actor-scope registrations. Two separate data assets preserve the eight authored values on the player and Erika enemy prefabs. Arrival and enemy fixture setup is adapted; the reflective defense fixture is replaced by direct model tests. Exact migration and follow-up validation are recorded in [[History/Records/Combat Defense Model and Timers]].

### Decisions and Tradeoffs

Locations below are **original line numbers in commit `4aceaa46`**, so they remain stable after the edits. “Done” includes an investigation resolved by an explanatory comment; “Unchanged” identifies a retained TODO and the missing decision or conflicting evidence.

#### AnimatorComponent.cs

Path: `Assets/Scripts/Components/Animator/AnimatorComponent.cs`.

| ID | Original line | TODO subject | Result and reason |
|---|---:|---|---|
| A01 | 20 | Move animator parameters and layers to a holder or partial class | Done: extracted the identifiers into `CharacterAnimatorParameters`, preserving names and hashes. |
| A02 | 103 | Move internal state into AnimatorModel | Unchanged: the block mixes presentation state with Unity controller, observer subscription, and disable/destroy lifetime state. The boundary between model state and adapter lifetime needs a decision; moving the whole block would conflate them. |
| A03 | 123 | Remove redundant Animator getter | Done: use the existing serialized animator field directly. |
| A04 | 125 | Remove concrete Character dependency | Unchanged: it receives animation observations and participates in root-motion ownership. A replacement callback/root-motion contract needs to be selected together; the current architecture explicitly permits this outer adapter collaboration. |
| A05 | 126 | Remove MovementComponent dependency | Unchanged: it is passed into `AnimatorRootMotionRelay`, which needs physical movement operations. Moving the parameter alone would hide rather than remove that dependency; no replacement ownership contract was specified. |
| A06 | 209 | Initialize before setting animator state | Done: initialize the newly assigned controller's state-machine receivers before restoring parameters in both profile application and reset. The receiver initialization only wires behaviour callbacks. |
| A07 | 216 | Explain/rename left-hand support flag | Unchanged: this flag really does represent left-hand attacks. Current action resolution and equipment presentation still support that path, contradicting the TODO's premise that it cannot happen. Confirm feature removal or retention first. |
| A08 | 217 | Is the already-default early return intended? | Done: documented that it avoids disturbing an already-active default controller. |
| A09 | 224 | Why reset to the default controller? | Done: documented restoration of the original prefab controller when the loadout has no animation profile. `Character.ApplyEquipmentLoadout` selects this branch. |
| A10 | 255 | Remove isLeftHandAttack argument | Unchanged: `Character.StartAttack` passes the real `AttackResolution.IsLeftHandAttack`. Removing it would change attack selection. Same feature decision as A07. |
| A11 | 271 | Move right-attack mapping to static utilities | Done: moved the pure mapping into the animator parameter utility. |
| A12 | 288 | Remove GetLeftAttackTrigger | Unchanged: it remains called by the left-hand path. Same feature decision as A07/A10. |

#### Character.cs

Path: `Assets/Scripts/Entities/Character/Character.cs`.

| ID | Original line | TODO subject | Result and reason |
|---|---:|---|---|
| C01 | 28 | Move normal attack speed to model/data, animator ownership | Unchanged: no animator data contract exists. Decide whether `1.0` is a fixed playback reset value or an authored per-profile setting before introducing data and migration. |
| C02 | 40 | Investigate EquipmentPresentation | Unchanged after investigation: it owns hand anchors, spawned equipment visuals, and active weapon runtimes; it is not merely a view DTO. No requested replacement boundary is specified. |
| C03 | 42 | Rework LadderClimber into components | Unchanged: it is already a MonoBehaviour/IEntityComponent shared by player and enemy traversal. A split needs explicit responsibility and lifetime boundaries, beyond changing its base type. |
| C04 | 45 | Explain/move aimTargetDistance to data | Unchanged: the serialized field has no current reader, and the character prefab retains `100`. Moving it to data would preserve unused configuration. Decide whether to remove obsolete aiming configuration or restore a consumer. |
| C05 | 50 | Serialize AttackComponent consistently | Unchanged: VContainer already supplies it as a required dependency. Decide which composition convention should be authoritative before migrating prefab references or changing the existing injection boundary. |
| C06 | 56 | Rename ItemCatalog / restrict class kinds | Unchanged: it is a shared catalog of item, weapon, shield, and consumable definitions. No target name or permitted type taxonomy was supplied. |
| C07 | 60 | Unused CharacterData field | Done: removed the stored field and assignment; retain the injected argument used to initialize attributes and currency. Adapted obsolete reflective fixture setup. |
| C08 | 66 | Unused active ItemId field | Done: removed the field and write; active inventory entry and consumable remain authoritative. |
| C09 | 81 | Simplify CanStartLadder conditions | Unchanged: the gates belong to independent systems. A cached lock flag would duplicate state and could become stale; no replacement capability policy was specified. |
| C10 | 111 | Categorize Configure dependencies | Done: ordered arguments and assignments by runtime, data, presentation, and components. |
| C11 | 130 | What does a null spawn position mean? | Done: documented preserving the instantiated prefab's world position. The factory instantiates with world position preserved and calls StageSpawn before activation/container construction. |
| C12 | 147 | Explain initialization input blocking | Done: documented the gate until the selected world-spawn animation or grace-arrival flow completes. Kept the gate at initialization to avoid an uncontrolled interval. |
| C13 | 175 | Rename now | Done: renamed to `currentTime`. |
| C14 | 191 | Too many Tick arguments | Unchanged: the adjacent state-machine call currently has two booleans; the following eligibility call has one expression. The intended target/alternative is unclear, so no wrapper or state object was invented. |
| C15 | 279 | Remove PlayGraceUnblock try/catch/finally | Unchanged: there is no catch. Exceptions already propagate; finally releases the phase/protection on cancellation. Removing it needs a replacement cleanup owner. |
| C16 | 298 | Remove EnterGraceRest try/catch/finally | Unchanged: there is no catch. The finally clears an unfinished RestStart transition on cancellation while leaving a completed RestIdle transition intact. |
| C17 | 334 | Remove ExitGraceRest try/catch/finally | Unchanged: there is no catch. The finally releases RestEnd/protection if awaiting the animation is cancelled. |
| C18 | 961 | Extract vector conversion extension | Done: added `Vector2Ext.ToUnityVector2` and updated the three Unity boundary conversion sites. |

#### CombatDefenseComponent.cs

Path: `Assets/Scripts/Entities/Combat/CombatDefenseComponent.cs`.

| ID | Original line | TODO subject | Result and reason |
|---|---:|---|---|
| D01 | 10 | Inherit the component base | Done: inherit `BaseComponent<CombatDefenseModel>` with model injection while retaining IEntityComponent and lifecycle registration. |
| D02 | 13 | Move tunable guard default to data | Done in follow-up: `CombatDefenseData.guardAngle` owns the tunable 120-degree default; the component constant is removed. |
| D03 | 18 | Move serialized configuration into Data | Done in follow-up: all eight tuning fields move to `CombatDefenseData`. Each prefab references its own asset, preserving independent authoring and existing values. The component retains only the data composition reference. |
| D04 | 38 | Use properties with private setters | Done: model state uses properties with private setters where exposed; the component delegates to its model instead of duplicating state. Private-only state remains private. |
| D05 | 41 | Replace poise recovery delay with ITimer | Done in follow-up: a model-owned ITimer uses an explicit recovery clock. Delay activity is sampled before advancing time, preserving recovery on the tick after expiration. |
| D06 | 42 | Replace guard-break countdown with ITimer | Done in follow-up: a model-owned ITimer shares the recovery clock, which advances only when the living-actor adapter forwards a positive tick. Existing TimerFactory callers still use Time.time. |
| D07 | 43 | Replace critical-opportunity countdown with ITimer | Done in follow-up: a model-owned ITimer uses a separate clock that pauses during critical state and resumes with its remaining duration. ResetStance resets both critical and guard timers. |
| D08 | 61 | Investigate IHealthComponent coupling | Done in follow-up: keep the required alive check on the Unity/entity adapter; the model and its direct tests have no health or entity dependency. A short ownership comment records this boundary. |
| D09 | 71 | Register defense in the VContainer layer | Unchanged: it is already registered there. Entity.RegisterComponent is a separate target-owned capability lookup used by entity commands; removing it would break that route. Centralizing entity registration needs a lifecycle design. |
| D10 | 72 | Improve modular test reuse by registration change | Unchanged for registration: same separate DI/entity-registry issue as D09. The follow-up independently achieves reusable defense-rule tests by constructing the model without an entity or component, but does not change capability-registration lifetime. |
| D11 | 80 | Rename SetBlocking | Done in follow-up: `SetBlockRequested` names the caller's request, which the model accepts only when its capability gates permit blocking. Updated all four Character callers. |
| D12 | 83 | Make blocking condition readable | Done: extracted the computed CanBlock policy and kept the requested block value separate, without another mutable flag. |
| D13 | 162 | Name guard-angle magic number | Done: use a local HALF_GUARD_ANGLE constant. |
| D14 | 213 | Explain zero delta time | Done: separate the non-advancing-time return from the dead-health gate and explain paused simulation. |
| D15 | 214 | Assert invalid delta time | Done: assert nonnegative delta time, preserving the existing nonpositive-time no-op. |
| D16 | 265 | Investigate hit event ownership | Unchanged: ResolveMeleeHitCommand publishes the result through defense; character/enemy reaction owners subscribe there. A different event owner must be selected before moving this live relay. |
| D17 | 274 | Decide assertion versus exception for damage | Done: removed the inverted assertion and helper; nonpositive poise/stance damage is a no-op, matching the pre-TODO behavior. No exception is needed for valid zero damage. |
| D18 | 275 | Remove damage assertion / clarify invulnerability | Done: invulnerability already exits ResolveMeleeHitCommand before meter damage. Restored nonpositive-damage rejection so zero cannot stagger, open a critical opportunity, or reset recovery delay. |

#### EnemyActionExecutor.cs

Path: `Assets/Scripts/Entities/Enemy/EnemyActionExecutor.cs`.

| ID | Original line | TODO subject | Result and reason |
|---|---:|---|---|
| E01 | 124 | Remove initialization flag | Unchanged: OnDisable/OnDestroy can run before explicit initialization. The flag protects interrupt/unsubscription against uninitialized dependencies; a replacement lifecycle guarantee is required. |
| E02 | 713 | Remove HandMode arguments, allegedly only used by exception | Unchanged: the switch uses HandMode to select one-handed versus two-handed critical-victim triggers, including lethal variants. Removing it would erase a live animation distinction. |
| E03 | 719 | Investigate trigger resets / controller architecture | Unchanged after checking the executor, `ErikaGreatSwordEnemy.controller`, and its validator: all four critical triggers plus GetUp are live transition inputs. Resets clear stale triggers before a new critical victim action and during cleanup after recovery. No controller defect was established; removing the cleanup needs a replacement transition design. |
| E04 | 769 | Move nested enum from middle of class | Done: moved DefenderReaction to the end of the class without changing its values or scope. |

### Initial-Pass Validation Evidence

- Static verification: all 70 extracted animator identifier declarations match the originals; serialized field declarations are unchanged; both new scripts have Unity-generated metadata; targeted diff whitespace checks pass.
- Independent review: no material correctness, lifetime, dependency-injection, serialization, or animation-routing findings.
- Unity 6000.3.11f1 compilation succeeded: `compilationFailed=false`, current console errors `0`.
- `CharacterArrivalTests`: **2 passed**, 0 failed/skipped/inconclusive, 0.51 seconds, asynchronous Edit Mode run.
- `CombatDefenseRecoveryTests`: six tests discovered, but the asynchronous run exceeded the **60-second caller budget** and was cancelled. Cancellation was confirmed; no pass/fail counts were produced. These six tests remain **unvalidated**. No retry or broader suite was run.
- Timeout evidence: start request accepted the exact defense fixture; last status was `running` at approximately 60 seconds. `cancel_tests` and subsequent `test_status` reported `cancelled`; Editor.log recorded `[PipelineTestRunner] Test run cancelled`. No preceding modal, assertion, or exception was logged; the cause was not established.
- Both runs used explicit `--mode editor --filter_type testName --async_tests true --timeout 60` with their individual fixture filters. Final runner inactive, Play Mode stopped, compilation/domain reload idle, all ten named open scenes clean. Historical seeded assertion entries were distinguished from current console errors.
- Coverage limit: actual runtime animation-profile swaps with callback delivery and general gameplay were not exercised. The initialization-order change is supported by inspection of receiver binding, not a runtime profile-swap test.

### Documentation Updated

This complete TODO ledger, [[History/Records/Combat Defense Model and Timers]], and the narrow current-architecture clarifications in [[Knowledge/Architecture/Systems/Character System]] and [[Knowledge/Architecture/Systems/Hitbox System]]. Follow-up validation supersedes the old defense-fixture coverage gap only where explicitly evidenced in its record.

### Follow-Up Validation Evidence

The Model/Data/timer follow-up compiled successfully, preserved all sixteen authored values across the two actor prefabs, and passed its single direct-model Edit Mode fixture: **10 passed**, 0 failed/skipped/inconclusive, 0.42 seconds. Independent source review found no material defects. Unity saved and reserialized the exact four assets, reported no current errors, and retained ten clean scenes. Complete actor-scope construction and gameplay remain untested; no broader or Play Mode run was performed. See [[History/Records/Combat Defense Model and Timers]] for the exact migration and coverage limits.

### Follow-Up

Each Unchanged row above is individually deferred under the user's instruction. No broader architecture plan or issue is marked complete by this pass.

Final re-audit distribution: Animator 6 done / 6 unchanged; Character 7 done / 11 unchanged; CombatDefense 15 done / 3 unchanged; EnemyActionExecutor 1 done / 3 unchanged. Every original comment has one ledger row, including adjacent comments with the same underlying decision.

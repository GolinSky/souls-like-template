---
title: Combat Defense Model and Timers
type: implementation-record
domains:
  - character
  - combat
  - dependency-injection
status: done
authority: historical
updated: 2026-09-22
source_commit: 4aceaa46811504dd0993a0d30227acd5cb8c3a2d
tags:
  - history/change
---

# Combat Defense Model and Timers

## Implementation Record Contract

### Outcome

Completed the explicit follow-up to [[History/Records/Character TODO Review]]: added `CombatDefenseModel` and `CombatDefenseData`, replaced all three recovery countdowns with `ITimer`, migrated both actor prefabs without changing tuning, and rechecked every TODO in the original commit.

### Why

The first pass deferred these five data/timer TODO comments. This pass preserves current gameplay and authoring while making their ownership explicit.

### Changed Files and Assets

`CombatDefenseData` owns authored configuration, `CombatDefenseModel` owns runtime state and recovery behavior, and `CombatDefenseComponent : BaseComponent<CombatDefenseModel>` retains Unity transforms, health gating, entity registration, and hit-result presentation notification.

Production scripts: `CombatDefenseData.cs`, `CombatDefenseModel.cs`, `CombatDefenseComponent.cs`, `Timer.cs`, `TimerFactory.cs`, `CharacterScopeInstaller.cs`, `EnemyScopeInstaller.cs`, and the four renamed block-request calls in `Character.cs`.

Asset migration targets:

- `Assets/Settings/Data/CharacterCombatDefenseData.asset` referenced by `Assets/Prefabs/Models/Character/Character.prefab`.
- `Assets/Settings/Enemy/ErikaMeleeCombatDefenseData.asset` referenced by `Assets/Prefabs/Models/Enemy/ErikaMeleeEnemy.prefab`.

The old reflective `CombatDefenseRecoveryTests` fixture is replaced by `Assets/Scripts/Editor/Tests/CombatDefenseModelTests.cs`, with ten direct tests and no scene objects. Manual component setup in `CharacterArrivalTests`, `EnemyReactionPolicyTests`, and `EnemyCriticalLifecycleTests` receives the required model.

### Decisions and Tradeoffs

- Each actor prefab retains its own tuning ownership through a `CombatDefenseData` reference. VContainer registers that exact asset and one model in each actor scope. No global data lookup or second mutable state store is introduced.
- `TimerFactory` gains an explicit clock overload; existing callers still use scaled Unity time. The model supplies a recovery clock for poise/guard and a critical-opportunity clock that stops advancing during a critical action.
- Sample whether poise recovery was delayed before advancing the clock, preserving recovery on the tick after expiration. Preserve zero-time/dead-actor pause, independent stance recovery, critical-state pause, guard expiration, and ResetStance behavior.
- The component continues to register with the owning Entity. That capability registration serves entity commands and is distinct from VContainer dependency registration. The model can be tested without an Entity, health component, or scene object.
- The hit-result event remains on the entity adapter, outside the model. Moving the combat notification route is not needed for data/state separation.

Live pre-migration snapshots were read through Unity before removing serialized fields. Only these two authored components reference the defense script GUID; no direct scene components or other asset attachments were found.

| Field | Character.prefab | ErikaMeleeEnemy.prefab |
|---|---:|---:|
| guardAngle | 120 | 120 |
| guardBreakDurationSeconds | 1.5 | 1.5 |
| maxPoise | 100 | 100 |
| poiseRecoveryPerSecond | 25 | 25 |
| poiseRecoveryDelaySeconds | 1 | 1 |
| maxStance | 100 | 100 |
| stanceRecoveryPerSecond | 10 | 10 |
| criticalOpportunityDurationSeconds | 2 | 2 |

The migration uses Unity's [prefab contents workflow](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/PrefabUtility.LoadPrefabContents.html) and saves data/prefabs through Unity APIs.

### Validation Evidence

- Final Unity 6000.3.11f1 compilation succeeded (`compilationFailed=false`). Current console errors are zero.
- All four authored assets were saved through Unity, then explicitly refreshed/reserialized/saved after legacy source-field removal. Fresh Unity reads verify both data references, all sixteen copied values, and the absence of all eight legacy component properties on both prefabs. Disk diffs show only the eight-value-to-reference replacement per prefab. No scene changes or manual save action are required.
- Independent source review found no material behavior, timer, lifetime, or scoped-injection defects.
- Static reconciliation against the exact latest-commit diff finds 52 added TODO comments, 23 still present, and 29 addressed. The report has exactly 52 rows with the same 29/23 distribution. The single extra current-source TODO predates that commit.
- `SoulsLike.Editor.Tests.Combat.CombatDefenseModelTests`: **10/10 passed**, 0 failed/skipped/inconclusive, 0.42 seconds. This was the only follow-up fixture run, with explicit Edit Mode, testName filtering, asynchronous execution, and a 60-second caller budget. No Play Mode or broader tests ran. The prior reflective fixture's timeout remains historical evidence; its replacement direct-model coverage now passed.
- Final test runner completed, Editor ready, compilation/domain reload idle, Play Mode stopped, all ten named open scenes clean, current compiler and console errors zero.
- Coverage limit: the direct model fixture does not build the complete character/enemy VContainer scopes, exercise their live health gates, or run gameplay. Prefab references and injection registration are supported by live asset verification and source review.

### Documentation Updated

This record, the complete original TODO ledger, [[Knowledge/Architecture/Systems/Character System]], and relevant ownership/recovery sections in [[Knowledge/Architecture/Systems/Hitbox System]].

### Follow-Up

The full ledger now accounts for all 52 original comments: 29 addressed and 23 retained with individual reasons. This follow-up resolves D02/D03 (data), D05/D06/D07 (timers), D08 (health boundary investigation), and D11 (block-request naming). Registration D09/D10 and hit-event ownership D16 remain explicit deferred decisions.

An older advisory-document conflict is marked for review in the Hitbox guide: its resolution cascade lists invulnerability before parry, while live code evaluates parry first. No combat-resolution order is changed here.

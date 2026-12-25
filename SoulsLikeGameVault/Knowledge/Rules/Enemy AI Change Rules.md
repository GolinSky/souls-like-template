---
title: Enemy AI Change Rules
type: guide
domains:
  - enemy
  - architecture
status: current
authority: required
verified: 2026-12-25
updated: 2026-12-25
context_keys:
  - enemy-ai-change
aliases:
  - ENEMY_AI_CHANGE_RULES
tags:
  - agent/context
  - vault/rules
  - flag/revisit
---
# Enemy AI Change Rules

How to tune, modify and extend enemy behaviour (`Assets/Scripts/Gameplay/Enemy`) without breaking its structure. Code style: [[Knowledge/Rules/Code Rules]]. Ownership and spawning: [[Knowledge/Architecture/Systems/Enemy System]]. Hits and defense: [[Knowledge/Architecture/Systems/Hitbox System]].

Ported from the Empire at War vault on 2026-12-15 and translated from RTS fleet AI to per-enemy melee AI. Class names checked against live source on 2026-12-25.

## Current Shape

- `EnemyController` is the per-enemy `ITickable`. It holds the current `EnemyGoal` (`Dormant`, `Idle`, `Patrol`, `Investigate`, `Combat`, `Search`, `ReturnHome`, `Dead`) and decides when it changes.
- Goal owners do the work of their goal: `EnemyCombatGoal` (spacing, attack pacing, the running attack, ladder approach), `EnemySearchGoal`, `EnemyPatrolGoal` (also the idle stand without a route). `EnemySteering` applies the profile's stationary and locked-facing limits to every move and turn.
- `EnemyPerception` and `EnemyMemory` turn `EnemyStimulus` into `TargetObservation`; `EnemyActionSelector` picks an `EnemyMove`; `EnemyActionExecutor` runs it through animator state behaviours.
- Tuning data lives in `EnemyBehaviourProfile` (perception, forget times, reaction delays, leash, patrol and search) and `WeaponMovesetDefinition` (moves).
- `EnemyGroupCoordinator` broadcasts ally alerts and hands out attack pressure slots (`TryAcquirePressureSlot`), which limit how many enemies press the player at once.

Revisit (`flag/revisit`): `Dormant`, `Investigate`, `ReturnHome` and `Dead` still live inside `EnemyController`, and it also decides every transition. Rule 3 states the target shape; apply it to new goals and to any goal you split out, and do not add new `Goal ==` checks outside the goal's own code meanwhile.

## Rules

1. **Data first.** Ranges, field of view, forget times, reaction delays, leash distances and move lists change in `EnemyBehaviourProfile` and `WeaponMovesetDefinition` assets, with no code.
2. **One owner per number.** A threshold lives as a constant or profile field in the class that owns the behaviour. Never copy it.
3. **New behaviour = new goal owner.** A new goal gets its own class holding its enter rule, exit rule and per-tick work, plus its place in the goal list. No `if (Goal == X)` outside that owner.
4. **When versus what.** When a goal starts or stops is its enter and exit rules. What the enemy does is its moves and motor calls. A change touches one.
5. **Group behaviour goes through `EnemyGroupCoordinator`.** Enemies never read each other's goals directly.
6. **Layers talk through contracts only:** perception → memory → goal → selector → executor. The selector never reads perception; the executor never picks moves.
7. **Every switch gets a hold.** Any new either/or decision (engage versus return, strafe versus attack, chase versus search) uses a minimum time, hysteresis band or commitment so it cannot flip each tick. Existing examples: `returnHysteresis`, `softLeashDistance` / `hardLeashDistance`.
8. **Every behaviour change ships with a test of the rule** in `Assets/Scripts/Tests/EnemyRuntime/` (Edit Mode), plus the in-game check it needs added to [[Work/User Acceptance Queue]].
9. **Determinism stays.** Randomness goes through `EnemyRandomStreams`, never `UnityEngine.Random`, so tests and repeat fights behave the same.
10. **One behaviour change per commit**, never mixed with a refactor.

## Where Each Rule Lands

| Rule | Place |
|---|---|
| 1 | `EnemyBehaviourProfile` and `WeaponMovesetDefinition` assets |
| 2 | The goal owner, `EnemyActionSelector`, or the profile; other classes read it through that owner |
| 3–4 | What: `EnemyCombatGoal`, `EnemySearchGoal`, `EnemyPatrolGoal`. When: `EnemyController`, except that a goal reports its own end by returning `false` |
| 5 | `EnemyGroupCoordinator` |
| 6 | `EnemyPerception`, `EnemyMemory`, `EnemyActionSelector`, `EnemyActionExecutor` |
| 7 | Profile fields; the goal's exit rule |
| 8 | `Assets/Scripts/Tests/EnemyRuntime/` (`EnemyActionSelectorTests`, `EnemyPerceptionMemoryTests`, `EnemyTimingTests`, …) |
| 9 | `EnemyRandomStreams` |

## Avoid

- A second copy of a threshold "for this one case" → rule 2.
- A special case added to `EnemyController.Tick` for one enemy type → it belongs in data or in a goal owner.
- Tuning by code when a profile asset holds the number.
- Playtesting a behaviour change in Play Mode as an agent → queue it for the user (root `AGENTS.md` → Test Execution).

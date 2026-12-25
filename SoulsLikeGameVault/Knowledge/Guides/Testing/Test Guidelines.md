---
title: Test Guidelines
type: guide
domains:
  - testing
status: current
authority: required
verified: 2026-12-15
updated: 2026-12-25
context_keys:
  - test-guidelines
aliases:
  - TEST_GUIDELINES
tags:
  - agent/context
  - vault/rules
  - flag/issue
---
# Test Guidelines

What a test should assert. How to select, run and time-box tests is in [[Knowledge/Guides/Testing/Unity Test Framework Test Flow]] and root `AGENTS.md` → Test Execution / Unity Test Safety. Ported from the Empire at War vault on 2026-12-15 with Souls-like patterns.

## Goal

- Tests catch broken wiring and broken logic, not balance changes.
- Retuning a weapon, enemy, stamina cost, poise value or item must not break a test.

## Rules

- Tests that read shipped data (`Assets/Settings`, prefabs, `EnemyCatalog`, item databases) never assert exact tuned values.
- Banned exact values: health, stamina, poise and stance, damage and defense, attack speed and recovery, i-frame and parry windows, move ranges, perception range and field of view, forget times, leash distances, souls and level-up costs, item counts in catalogs.
- Assert wiring and relationships instead (see Patterns).
- When behaviour depends on a tuned value, read it from the asset; never repeat the number.
- Logic tests that build their own inputs (`ScriptableObject.CreateInstance`, hand-made models) may use literal numbers.
- Fixed design facts may stay exact: enum identity, slot counts the UI layout depends on, asset paths and Addressables keys.
- Go through the public API. Reflection into private state only in state-corruption safety tests ([[Knowledge/Rules/Runtime State Safety]]); convert older reflection tests when their class is refactored ([[Knowledge/Rules/Code Rules]] → Tests).
- A fake implements an interface only where the real class cannot run in Edit Mode (scene objects, files, wall-clock time): `FakeInputService`, `FakeSaveService`, `FakeSceneService`, `FakeAudioService`. Otherwise test with the real class.
- Every behaviour change ships with a test of the rule it changes; enemy changes also follow [[Knowledge/Rules/Enemy AI Change Rules]] rule 8.

## Patterns

| Instead of | Assert |
|---|---|
| `catalog.Definitions.Count == 3` | every definition has a profile, a moveset and a unique id; count ≥ 1 |
| `MaxHealth == 450` | `MaxHealth > 0`; damage tests read `healthData` from the asset |
| `LightAttackStamina == 12` | heavy cost > light cost > 0, both read from the asset |
| `ParryWindow == 0.2f` | window > 0 and ends before the attack's active frames end |
| `PoiseDamage == 30` | a stagger happens exactly when accumulated poise damage ≥ the asset's poise |
| `PerceptionRange == 12` | `closeAwarenessRange < perceptionRange`; `softLeash < hardLeash` |
| `searchSeconds == 4f` | timing tests advance by the profile's own value, not a literal |
| `WeaponDamage == 120` | expected damage computed from the weapon definition and defense data |

## Edge Cases

- NUnit: `Does.Contain(x).And.Contain(y)` on an enum array resolves to the string overload → use `Is.SupersetOf(new[] { x, y })`.
- A transient `ScriptableObject` used across `AssetDatabase.Refresh` → set `hideFlags = HideFlags.DontUnloadUnusedAsset` and destroy it in `finally`.
- Timing and scheduling tests assert limits, order and eventual completion, never a wall-clock budget. Inject time (`FakeGameplayClock`, or the `Func<float>` of `Timer`) instead of waiting.
- A new field paired with a target → test every clear path. A batch processor → test that a throwing entry is not replayed ([[Knowledge/Rules/Runtime State Safety]] → Tests).
- Animator contract tests load the real controller with `AssetDatabase.LoadAssetAtPath`; they assert state names, transitions and parameters, not clip lengths.

Open issues (`flag/issue`), found 2026-12-15 and not changed here:

- `Editor/Tests/Configuration/EnemyCatalogTests.cs` asserts `catalog.Definitions.Count` is exactly `3` on the shipped catalog; adding an enemy breaks it. Next action: replace it with a relational assertion when the file is next touched.
- 18 test files read private state through reflection (`BindingFlags.NonPublic` / `GetField`), for example `CharacterArrivalTests`, `MovementComponentRollContractTests`, `ElevatorInteractionTests`, `EnemyHealthUiLifetimeTests`. Convert each when its class is refactored; no mass rewrite.

## Files

- Edit Mode tests: `Assets/Scripts/Editor/Tests/<Area>/`.
- Runtime-assembly tests: `Assets/Scripts/Tests/CharacterRuntime/`, `Assets/Scripts/Tests/EnemyRuntime/`.

---
title: VContainer Lifecycle
type: architecture
domains:
  - architecture
  - dependency-injection
status: current
authority: required
verified: 2026-12-15
updated: 2026-12-26
context_keys:
  - vcontainer-lifecycle
aliases:
  - VCONTAINER_LIFECYCLE
tags:
  - agent/context
  - flag/issue
---
# VContainer Lifecycle

How scopes are built, how their callbacks run, and how they are torn down. VContainer `1.19.0` (`jp.hadashikick.vcontainer`, git tag in `Packages/manifest.json`); settings in `Assets/Settings/VContainer/VContainerSettings.asset`. Injection style: root `AGENTS.md` → Dependency Injection. Code rules: [[Knowledge/Rules/Code Rules]].

Ported from the Empire at War vault on 2026-12-15 and rewritten for this project. Empire at War runs its own ordered lifecycle coordinator; this project uses VContainer's entry points directly, so only the generic rules carry over. Scopes and registrations checked against live source and serialized scopes on that date.

## Scope Hierarchy

| Scope | Created by | Holds |
|---|---|---|
| `ProjectScope` | `Prefabs/View/VContainer/ProjectScope.prefab`, set as root in `VContainerSettings` | Project-wide services: `GameOrchestrator`, input, scenes, the gameplay clock, save, settings, audio, layers, assets, storage, `EntityLocator`. |
| `SharedSceneScope` | `Prefabs/View/VContainer/SharedScope.prefab`, placed in `DefaultLocation.unity` and sandbox scenes | `UiFactory`, `IUiService`, popups, fade. |
| `LoadingScope` | `Prefabs/View/VContainer/LoadingScope.prefab` | Loading UI (`LoadingUiController` entry point). |
| `MainMenuScope` | `Prefabs/View/VContainer/MainMenuScope.prefab`, parent `SharedSceneScope` | Main menu and settings UI; `MainMenuOrchestrator` entry point. |
| `CoreScope` | `Prefabs/View/VContainer/CoreScope.prefab`; in `DefaultLocation.unity` its parent is overridden to `SharedSceneScope` | Gameplay scene services: camera, grace, enemies, targeting, travel, UI controllers, `CharacterFactory`, `EnemyFactory`; `CoreGameOrchestrator` entry point. |
| `CharacterScopeInstaller : EntityLifetimeScope` | `CharacterFactory.CreateCharacter` → `CreateChildFromPrefab` | One player: commands, models, action state machine, HUD and menu UI controllers. |
| `EnemyScopeInstaller : EntityLifetimeScope` | `EnemyFactory` → `CreateChildFromPrefab` | One enemy: health, defense, perception, selector, goal owners, `EnemyController`. |
| Per-screen child scope | `UiFactory.CreateUi<TUi>` → `RootScope.CreateChild` | The screen's `TUi` component, registered from the hierarchy. |

## Rules

- **Entry points are VContainer's.** Implement `VContainer.Unity` interfaces (`IInitializable`, `IStartable`, `ITickable`, `ILateTickable`, `IPostTickable`, `IPostLateTickable`, …) and register the class with `RegisterEntryPoint` or `.AsImplementedInterfaces()`. Do not add `Update` loops to plain C# work.
- **Do not depend on order between entry points of the same phase.** VContainer does not document one. When one service must run before another, the owner calls both explicitly in one tick, or the second reacts to the first's event ([[Knowledge/Rules/Code Rules]] → Order).
- **Teardown is `IDisposable`.** VContainer disposes `Singleton` and `Scoped` registrations that implement `IDisposable` when their `LifetimeScope` is destroyed. Unsubscribe everything you subscribed in `Initialize` there.
- **Every child scope created in code has an owner that disposes it.** VContainer does not dispose a child scope made with `CreateChild` / `CreateChildFromPrefab` for you; the owner keeps the reference and calls `Dispose()` on unload. Today: `CharacterFactory.Dispose` and `EnemyDespawnHandler` own entity scopes; a screen owns its scope, because `UiFactory` makes the scope a child of the screen.
- **Entity scopes build once.** `EntityLifetimeScope.BuildOnce` throws on a second build. A factory stages the instance, configures the scope, activates it, then builds.
- **Composition roots register** ([[Knowledge/Rules/Code Rules]] → Composition and Unity Entry Points). `Configure` and `RegisterBuildCallback` wire objects; they do not run game flow.
- **Failed creation cleans up.** If a factory throws after creating a scope, dispose that scope before the exception leaves the factory, so a half-built entity does not stay in the scene. `CharacterFactory` and `EnemyFactory` do this.
- **The most-parameters constructor wins**, private ones included. Never add a longer private constructor to a container-built class.

## Edge Cases

- A screen's scope is not optional: it runs the entry points of the screen's component (`BasePopup.Initialize` binds the buttons).
- A renamed scope loses its children. Scope: any `LifetimeScope` whose type name or namespace changes. Cause (confirmed in `ParentReference.cs`): `parentReference.TypeName` in prefabs and scenes stores the parent's full type name as text, without the assembly. VContainer ignores a name it cannot find, uses the root `ProjectScope`, and clears the name at the next save. Fix: update every `parentReference.TypeName` in the same commit as the rename; an assembly move needs no change. Evidence: `ScopeParentReferenceTests` fails on a stale name and on a wrong parent of `MainMenuScope` or `CoreScope`. Remaining: the user check in [[Work/User Acceptance Queue]]. Plan: [[Work/Review/Clean Architecture Refactor Waves]].

Open issues (`flag/issue`) found while writing this note; each needs its own fix and is not changed here:

- `UiFactory` loads `AssetMappingData` by the literal key `"AssetMappingData"` (magic string, [[Knowledge/Rules/Code Rules]] → Strings and Loading).
- `CoreScope.prefab` names `MainMenuScope` as its parent; `DefaultLocation.unity` overrides it to `SharedSceneScope`. Another scene using the prefab without the override would parent gameplay to the main menu. Confirm in Unity before relying on the prefab default.

## Files

- `Assets/Scripts/Composition/Scopes/` — `ProjectScope`, `SharedSceneScope`, `LoadingScope`, `MainMenuScope`, `CoreScope`, `EntityLifetimeScope`.
- `Assets/Scripts/Composition/Installers/` — `CharacterScopeInstaller`, `EnemyScopeInstaller`.
- `Assets/Scripts/Composition/Factories/` — `CharacterFactory`, `EnemyFactory`, `UiFactory`, `BaseFactory`, `EnemyDespawnHandler`.
- `Assets/Prefabs/View/VContainer/` — scope prefabs.
- Tests: `Assets/Scripts/Editor/Tests/VContainer/` — `CharacterScopeInstallerTests`, `EntityFactoryFailureTests`, `ScopeParentReferenceTests`, `UiFactoryTests`.

---
title: Project Organization
type: architecture
domains:
  - project-structure
  - assets
  - architecture
status: current
authority: required
verified: 2026-12-26
source_commit: 41a1b043
updated: 2026-12-26
context_keys:
  - module-rules
aliases:
  - PROJECT_ORGANIZATION
  - Module Rules
tags:
  - agent/context
---
# Project Organization

- **Scripts are feature-first:** the folder is the module. A test enforces which module may use which.
- **Assets are type-first:** the root folder is the asset type; sub-folders are the domain.

Written from the live tree on 2026-12-25. History and evidence of the move: [[Work/Review/Clean Architecture Refactor Waves]].

## Module Map

All paths are under `Assets/Scripts`.

| Folder | Holds |
|---|---|
| `Core/` | Code with no feature: `Model`, `Data`, `IObserver`, `Extensions/`, `Timer/`, `EditorSerialization/`, `IdGeneration/`, plus the contracts every layer shares: `States/` (game and combat state) and `Persistence/` (`ISaveService`, `IStorageRegistry`). |
| `Gameplay/Entities/` | `IEntity`, `ViewEntity`, `EntityLocator`, base components, entity commands, visibility. |
| `Gameplay/Character/` | `Character`, `PlayerController`, `Input/`, `Audio/`, `PlayerSession/`, and `Runtime/` (the engine-free assembly `SoulsLike.Character.Runtime`). |
| `Gameplay/Enemy/` | Controller, goals, perception, action selection and execution, spawning, catalog. |
| `Gameplay/Combat/` | Hit resolution, defense, criticals, `Attack/`, `Health/`, `Targeting/`. |
| `Gameplay/Movement/` | The player motor and its data. |
| `Gameplay/Animation/` | `AnimatorComponent`, animator parameters, state behaviours. |
| `Gameplay/Equipment/` | Equipment, `Inventory/`, `Items/`. |
| `Gameplay/World/` | `Interactions/`, `Grace/`, `GroundItems/`, `Ladder/`, `Elevator/`, `Travel/`, `Spawn/`. |
| `Platform/<Service>/` | Engine-facing services: `Assets`, `Audio`, `Camera`, `Input`, `Layer`, `Navigation`, `PreviewRender`, `Rendering`, `Save`, `Scenes`, `Settings`, `Storage`. |
| `Ui/<Screen>/` | One folder per screen, plus `Base`, `Navigation`, `Popups` and `Fade`. Structure of a screen: [[Knowledge/Guides/UI/UI Code Build Guide]]. |
| `Flow/` | Scene entry points: `Core/`, `Game/`, `MainMenu/`. |
| `Composition/` | `Scopes/`, `Installers/`, `Factories/`, and the VContainer `Extensions/`. |
| `Editor/` | Editor tools, `Automation/` (project CLI commands, ProBuilder), `LevelUp/`, `Ui/`, and Edit Mode tests in `Tests/<Area>/`. |
| `Tests/` | Test assemblies `CharacterRuntime/` and `EnemyRuntime/`. |

`Editor/` and `Tests/` are not production modules; the rules below do not cover them.

### Namespaces

- `Core`, `Flow` and `Composition` each use one namespace: `SoulsLike.Core`, `SoulsLike.Flow`, `SoulsLike.Composition`.
- Other modules use `SoulsLike.<Layer>.<Module>`, for example `SoulsLike.Gameplay.Enemy`. Sub-folders add nothing: `Gameplay/World/Ladder` is `SoulsLike.Gameplay.World`.
- Three namespaces differ from their folder, because the folder name would hide a type:

| Folder | Namespace | Would hide |
|---|---|---|
| `Gameplay/Character` | `SoulsLike.Gameplay.Characters` | the `Character` class |
| `Platform/Camera` | `SoulsLike.Platform.Cameras` | `UnityEngine.Camera` |
| `Ui/System` | `SoulsLike.Ui.SystemMenu` | the .NET `System` namespace |

- Editor code uses `SoulsLike.Editor` and `SoulsLike.Editor.<Area>`; test assemblies use `SoulsLike.Tests.<Suite>`.

## Module Rules

| Rule | Statement |
|---|---|
| R1 | `Core` names no other project module. |
| R2 | Only `Composition` names `Composition` types. |
| R3 | `Gameplay` names no `Ui`, `Flow`, `Platform/Save` or `Platform/Storage` type. |
| R4 | `Platform` names no `Ui`, `Flow` or `Gameplay` type. |
| R5 | Only `Composition` and `Flow` name `Flow` types. |
| R6 | Outside `Composition`, VContainer appears only as entry-point interfaces (`IInitializable`, `IStartable`, `I*Tickable`) and `[Inject]`. |
| R7 | Types deriving from `Model` name no `UnityEngine` type. |

- Allowed: anything → `Core`; `Gameplay` → `Platform` (except Save and Storage); `Ui` → `Gameplay`, `Platform`; `Flow` → `Gameplay`, `Ui`, `Platform`; `Composition` → all.
- Modules of one layer may use each other: no rule covers `Gameplay` → `Gameplay` or `Ui` → `Ui`.
- **When a rule blocks a call, invert it.** The module that calls owns the interface; the outer module implements it; `Composition` binds them. Example: `IItemAcquisitionHud` sits in `Gameplay/World/GroundItems` and `PlayerHudUiController` implements it. `IEnemyFactory` sits in `Gameplay/Enemy` and `Composition` implements it.
- **`Platform` takes gameplay facts as plain values.** The camera gets a `CameraLockOnTarget` struct each frame instead of reading the entity.
- A contract that several layers call goes to `Core`, like `ISaveService`.

## Enforcement

`DependencyDirectionTests` reads the compiled IL of the production assemblies, so it sees method bodies and generic arguments, not only `using` lines. Its files are in `Assets/Scripts/Editor/Tests/Architecture/`:

| File | Role |
|---|---|
| `DependencyModules.txt` | Folder → module. The longest matching path wins. A type in an unlisted folder fails the test. |
| `DependencyExceptions.txt` | Known violations, one edge per line. |
| `DependencyRules.cs` | R1–R7 as code. |

- **The exception list only shrinks.** A new violation fails the test, and so does a line that no longer applies. Fix the reference instead of adding a line; adding one needs the user's approval.
- The list is empty since 2026-12-26.
- After a rename, copy the new line from `Logs/DependencyCheck/DependencyExceptions.proposed.txt`, which every run writes.
- A new screen or service folder needs its line in `DependencyModules.txt` in the same commit.
- The test does not check namespaces. Review them by hand.
- `ScopeRegistrations.txt` next to it pins what each scope registers; a changed registration changes that file.

Run it with `-TestName DependencyDirectionTests` ([[Knowledge/Guides/Tooling/Tooling Index]]) after any change that adds a file, a folder or a reference between modules.

## Where New Code Goes

| Code | Folder |
|---|---|
| Part of one gameplay feature (component, model, data, state) | `Gameplay/<Feature>/` |
| Item or equipment definition | `Gameplay/Equipment/Items/` |
| Engine-facing service with no gameplay rule | `Platform/<Service>/` |
| Screen, presenter, UI controller | `Ui/<Screen>/` |
| Scene entry point | `Flow/<Scene>/` |
| Scope, installer, factory, registration | `Composition/` |
| Interface between modules | The module that calls it |
| Pure helper or contract with no feature | `Core/` |
| Editor tool; its Edit Mode tests | `Editor/`; `Editor/Tests/<Area>/` |

- One top-level type per file, named after the type (root `AGENTS.md` → C# File Organization).
- Add sub-folders only for a large feature.

### Moving or Renaming Code

- Move each file with its `.meta`, so its GUID and every prefab and scene reference survive. `Tools/Refactor/run_specs.sh` does this in bulk; it needs a closed Editor and a clean working tree.
- Before renaming a type, check the places that find it by name: `AssetMappingData` UI keys, Addressables keys built with `nameof`, animator state names, Editor tools, and the parent of a VContainer scope (`parentReference.TypeName` in prefabs and scenes). `AssetKeyTests` covers the first two and `ScopeParentReferenceTests` the last.
- The scope parent is the full type name as text, so a new namespace breaks it too. VContainer reports no error, and the next save of the scene empties the field.

## Asset Folders

| Folder | Holds |
|---|---|
| `Art/` | `Models/` (meshes by category, e.g. `Characters/`), `Materials/` (by feature: `Grace/`, `GroundItems/`, shared templates), `Textures/` (UI sets: `InventoryUI/`, `EquipmentUI/`, `ItemIcons/`, …), `Animation/` (controllers, clips, masks), `Shaders/`, `Fonts/`, `DefaultLocation/` (location art), `Reference/`. |
| `Audio/` | `AmbienceMusic/`. Add `Sfx/` when the first sound effect lands. |
| `Prefabs/` | `Models/` (physical: `Character`, `Enemy`, `Equipment`, `Item`, `Grace`, `Ladder`, `Elevator`), `Ui/` (one folder per screen, plus `UiElements/`), `View/` (non-physical: `Camera`, `Services`, `VContainer` scope prefabs). |
| `Settings/` | `Data/` (game data ScriptableObjects incl. `AssetMappingData`, with `Enemy/` and `Items/`), `Player/`, `Input/`, `RenderPipelines/` (URP assets, renderers, global settings and volume profiles), `Build Profiles/`, `VContainer/` (`VContainerSettings`). |
| `Scenes/` | Game scenes and their generated lighting (`DefaultLocation/` with zone scenes). |
| `Sandbox/` | `Scenes/`, `Prefabs/` for technical tests and demos. |
| `Prototypes/` | `ProBuilder/` graybox geometry ([[Work/Plans/ProBuilder Integration and Agent Skills]]). |
| `Plugins/` | Core packages: `Demigiant` (DOTween), `DoubleL`, `TextMesh Pro`. |
| `ThirdParty/` | Vendor assets (`MPUIKit`, `StarterAssets`, `Jorjouto`, `LeartesStudios`, `GabrielAguiarProductions`, `DoubleL`). Do not reorganize vendor layouts. |
| `Resources/` | Bootstrap only: `DOTweenSettings.asset`. |
| `AddressableAssetsData/` | Addressables configuration; never change its structure. |

## Placement Rules (assets)

1. **Type-first:** an asset goes in the root folder of its type (a weapon mesh in `Art/Models`, not `Prefabs`).
2. **Art is `Art`:** shaders live in `Art/Shaders`.
3. **Prefabs have three tiers:** `Models/` (physical), `Ui/` (interface), `View/` (orchestration and scopes).
4. **Addressables:** never change the `AddressableAssetsData` structure; referenced assets may move through Unity.
5. **Resources stay minimal:** bootstrap assets only.
6. **Move and rename only through Unity** (`AssetDatabase.MoveAsset`) so `.meta` GUIDs and references survive (root `AGENTS.md` → Unity Asset Persistence).

## Edge Cases

- Edit Mode tests live under `Scripts/Editor/Tests/`, while the two test assemblies live under `Scripts/Tests/`.
- Each top-level module folder is one assembly, and `Gameplay` holds one more. `Assembly-CSharp` has only third-party scripts (StarterAssets, DoubleL and demo code) and sees all of these without a setting. A new asmdef must list each one it uses.
  - `Core` (`SoulsLike.Core`): engine, no project references, so the compiler enforces R1.
  - `Platform` (`SoulsLike.Platform`): one assembly for all services. It references only `SoulsLike.Core` and packages, so the compiler enforces R4. A service that needs a new package adds it to `SoulsLike.Platform.asmdef`.
  - `Gameplay` (`SoulsLike.Gameplay`): one assembly for all features, because they reference each other. It references `SoulsLike.Core`, `SoulsLike.Platform`, `SoulsLike.Character.Runtime` and packages, so it cannot name a `Ui`, `Flow` or `Composition` type. The test alone still guards `Platform/Save` and `Platform/Storage`.
  - `Gameplay/Character/Runtime` (`SoulsLike.Character.Runtime`), nested inside `Gameplay`: no engine and no project references.
  - `Ui` (`SoulsLike.Ui`): one assembly for all screens. It references `Gameplay`, `Platform`, `Core` and UI packages, so it cannot name a `Flow` or `Composition` type.
  - `Flow` (`SoulsLike.Flow`): references `Ui`, `Gameplay`, `Platform` and `Core`.
  - `Composition` (`SoulsLike.Composition`): references every other module, and none references it, so the compiler enforces R2.
- A script directly in `Assets/Scripts`, or in a new top-level folder without an asmdef, compiles into `Assembly-CSharp`. `EveryProductionType_HasAModule` fails on it.
- An asmdef cannot use code under `Assets/Plugins` that has no asmdef, such as the DOTween modules (`Image.DOFade`). `DOTween.dll` itself is available.
- A new production assembly also needs its entry in `CompiledAssemblyReader.PRODUCTION_ASSEMBLIES` and `SourceTypeIndex.PROJECT_ASMDEFS`; without them the dependency test does not read it.
- Enemy code compiles into `SoulsLike.Gameplay`; `SoulsLike.Enemy.Runtime.Tests` is a test assembly with no matching `SoulsLike.Enemy.Runtime`.
- The interfaces of the scene orchestrators do not sit in `Flow`, because R5 keeps `Flow` types out of other modules: `ICoreGameOrchestrator` is in `Gameplay/World`, `IGameOrchestrator` in `Gameplay/World/Travel`, `IMainMenuOrchestrator` in `Ui/MainMenu`.

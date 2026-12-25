---
title: Project Organization
type: architecture
domains:
  - project-structure
  - assets
status: needs-review
authority: advisory
verified: 2026-12-15
updated: 2026-12-25
aliases:
  - PROJECT_ORGANIZATION
tags:
  - status/needs-review
---
# Project Organization

- **Assets are type-first:** the root folder is the asset type; sub-folders are the domain.
- **Scripts are feature-first:** the folder is the module. The module tree and one-way rules live in [[Work/Plans/Clean Architecture Refactor Waves]]; W9 of that plan rewrites this note.

Rewritten on 2026-12-15 from live folders; the script tables follow the W4 folder moves of 2026-12-25. Status stays `needs-review` until W9.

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

## Scripts (`Assets/Scripts`)

| Folder | Holds today |
|---|---|
| `Gameplay/` | One folder per feature: `Entities/`, `Character/` (incl. `Runtime/` assembly `SoulsLike.Character.Runtime`), `Enemy/`, `Combat/`, `Movement/`, `Animation/`, `Equipment/` (with `Inventory/`, `Items/`), `World/` (`Interactions/`, `Grace/`, `Ladder/`, `Elevator/`, `Travel/`, `Spawn/`). |
| `Composition/` | `Scopes/`, `Installers/`, `Factories/` (character, enemy, UI, base) and VContainer `Extensions/`. |
| `Core/` | `Model` and `Data` base types, `IObserver`, `Extensions/`, `Timer/`, `EditorSerialization/`, `IdGeneration/`. |
| `Platform/` | One folder per engine-facing service: `Assets/`, `Audio/`, `Camera/`, `Input/`, `Layer/`, `Navigation/`, `PreviewRender/`, `Rendering/`, `Save/`, `Scenes/`, `Settings/`, `Storage/`. |
| `Flow/` | Scene entry points: `Core/`, `Game/`, `MainMenu/`. |
| `Ui/` | One folder per screen (`Base/`, `Inventory/`, `PauseNavigation/`, …) per [[Knowledge/Guides/UI/UI Code Build Guide]]. |
| `Editor/` | Editor tools; `Automation/` (project CLI commands); `Ui/` (button editors); Edit Mode tests in `Editor/Tests/<Area>/`. |
| `Tests/` | Runtime-assembly test suites: `CharacterRuntime/`, `EnemyRuntime/` (each with its own `.asmdef`). |

### Where a New File Goes (current layout)

| Code | Folder |
|---|---|
| Part of one gameplay feature (its component, model, data, state) | `Gameplay/<Feature>/` |
| Engine-facing service with no gameplay rule | `Platform/<Area>/` |
| Scope, installer, factory, registration | `Composition/` |
| Scene entry point | `Flow/<Scene>/` |
| Screen, presenter, UI controller | `Ui/<Feature>/` |
| Item or equipment definition | `Gameplay/Equipment/Items/` |
| Editor tool | `Editor/`; its Edit Mode tests in `Editor/Tests/<Area>/` |
| Pure helper with no feature | `Core/` |

- One top-level type per file, named after the type (root `AGENTS.md` → C# File Organization).
- Sub-folders only for a large feature.

## Placement Rules (assets)

1. **Type-first:** an asset goes in the root folder of its type (a weapon mesh in `Art/Models`, not `Prefabs`).
2. **Art is `Art`:** shaders live in `Art/Shaders`.
3. **Prefabs have three tiers:** `Models/` (physical), `Ui/` (interface), `View/` (orchestration and scopes).
4. **Addressables:** never change the `AddressableAssetsData` structure; referenced assets may move through Unity.
5. **Resources stay minimal:** bootstrap assets only.
6. **Move and rename only through Unity** (`AssetDatabase.MoveAsset`) so `.meta` GUIDs and references survive (root `AGENTS.md` → Unity Asset Persistence).

## Edge Cases

- Edit Mode tests live under `Scripts/Editor/Tests/`, while runtime-assembly tests live under `Scripts/Tests/`. Keep that split until the refactor plan decides otherwise.
- Only `Gameplay/Character/Runtime` has its own runtime assembly (`SoulsLike.Character.Runtime`). Enemy code compiles into `Assembly-CSharp`; `SoulsLike.Enemy.Runtime.Tests` is a test assembly with no matching `SoulsLike.Enemy.Runtime`.

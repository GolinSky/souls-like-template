---
title: Project Organization
type: architecture
domains:
  - project-structure
  - assets
status: needs-review
authority: advisory
verified: 2026-12-15
updated: 2026-12-15
aliases:
  - PROJECT_ORGANIZATION
tags:
  - status/needs-review
---
# Project Organization

- **Assets are type-first:** the root folder is the asset type; sub-folders are the domain.
- **Scripts are layer-first today** (`Components`, `Entities`, `Services`, …). The intended direction is feature-first with one-way module rules, as in Empire at War; that move is a separate refactor plan (Phase 7 of [[Work/Plans/Vault Restructure and Engineering Guidance Migration]]). Until it lands, place new scripts by the current table below.

Rewritten on 2026-12-15 from live folders; it replaces a version that listed Mirror and a root-less `Editor/`. Status stays `needs-review` until the scripts layout decision is made.

## Asset Folders

| Folder | Holds |
|---|---|
| `Art/` | `Models/` (meshes by category, e.g. `Characters/`), `Materials/` (by feature: `Grace/`, `GroundItems/`, shared templates), `Textures/` (UI sets: `InventoryUI/`, `EquipmentUI/`, `ItemIcons/`, …), `Animation/` (controllers, clips, masks), `Shaders/`, `Fonts/`, `DefaultLocation/` (location art), `Reference/`. |
| `Audio/` | `AmbienceMusic/`. Add `Sfx/` when the first sound effect lands. |
| `Prefabs/` | `Models/` (physical: `Character`, `Enemy`, `Equipment`, `Item`, `Grace`, `Ladder`, `Elevator`), `Ui/` (one folder per screen, plus `UiElements/`), `View/` (non-physical: `Camera`, `Services`, `VContainer` scope prefabs). |
| `Settings/` | `Data/` (game data ScriptableObjects incl. `AssetMappingData`, with `Enemy/` and `Items/`), `Player/`, `Input/`, `RenderPipelines/`, `HDRPDefaultResources/`, `Build Profiles/`, `VContainer/` (`VContainerSettings`). |
| `Scenes/` | Game scenes and their generated lighting (`DefaultLocation/` with zone scenes). |
| `Sandbox/` | `Scenes/`, `Prefabs/` for technical tests and demos. |
| `Prototypes/` | `ProBuilder/` graybox geometry ([[Work/Plans/ProBuilder Integration and Agent Skills]]). |
| `Plugins/` | Core packages: `Demigiant` (DOTween), `DoubleL`, `TextMesh Pro`. |
| `ThirdParty/` | Vendor assets (`MPUIKit`, `StarterAssets`, `Jorjouto`, `LeartesStudios`, `GabrielAguiarProductions`, `DoubleL`). Do not reorganize vendor layouts. |
| `Resources/` | Bootstrap only: `DOTweenSettings.asset`. |
| `Editor/` | `Automation/` (project editor automation outside `Scripts/`). |
| `AddressableAssetsData/` | Addressables configuration; never change its structure. |

## Scripts (`Assets/Scripts`)

| Folder | Holds today |
|---|---|
| `Entities/` | Entity aggregates and their runtime classes: `Character/` (incl. `Runtime/` assembly `SoulsLike.Character.Runtime`), `Enemy/`, `Combat/`, `Elevator/`, `Ladder/`, `BaseEntity/`. |
| `Components/` | Reusable components by capability: `Movement`, `Attack`, `Health`, `Inventory`, `Equipment`, `Targeting`, `Animator`, `Animations`, `Audio`, `Visibility`. |
| `Interactions/` | `IInteractable`, `InteractionController`, prompts, `GraceSystem` / `GraceView`. |
| `Items/` | Item, weapon, shield and consumable definitions and databases; ground items. |
| `Composition/` | `Scopes/`, `Installers/`, `Factories/` (character, enemy, UI, base) and VContainer `Extensions/`. |
| `Core/` | `Model` and `Data` base types, `IObserver`, `Extensions/`, `Timer/`, `EditorSerialization/`, `IdGeneration/`. |
| `Services/` | Project and scene services (assets, audio, camera, input, save, scenes, settings, UI service, …). |
| `Orchestrators/` | Scene entry points: `Core/`, `Game/`, `MainMenu/`. |
| `Ui/` | One folder per screen (`Base/`, `Inventory/`, `PauseNavigation/`, …) per [[Knowledge/Guides/UI/UI Code Build Guide]]. |
| `Rendering/` | Render settings helpers. |
| `Editor/` | Editor tools; Edit Mode tests in `Editor/Tests/<Area>/`. |
| `Tests/` | Runtime-assembly test suites: `CharacterRuntime/`, `EnemyRuntime/` (each with its own `.asmdef`). |

### Where a New File Goes (current layout)

| Code | Folder |
|---|---|
| Part of one entity (its component, model, data, state) | `Entities/<Entity>/`, or `Components/<Capability>/` when several entities share it |
| Scene or project service | `Services/<Area>/` |
| Scope, installer, factory, registration | `Composition/` |
| Scene entry point | `Orchestrators/<Scene>/` |
| Screen, presenter, UI controller | `Ui/<Feature>/` |
| Item or equipment definition | `Items/` |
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

- `Interactions/` holds the grace system next to generic interaction code; a feature-first move would split them.
- Edit Mode tests live under `Scripts/Editor/Tests/`, while runtime-assembly tests live under `Scripts/Tests/`. Keep that split until the refactor plan decides otherwise.
- Only `Entities/Character/Runtime` has its own runtime assembly (`SoulsLike.Character.Runtime`). Enemy code compiles into `Assembly-CSharp`; `SoulsLike.Enemy.Runtime.Tests` is a test assembly with no matching `SoulsLike.Enemy.Runtime`.

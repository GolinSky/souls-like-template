---
title: UI Refactoring Playbook
type: architecture
domains:
  - ui
status: current
authority: advisory
verified: 2026-12-15
updated: 2026-12-15
aliases:
  - UI_REFACTORING_PLAYBOOK
tags:
  - flag/issue
---
# UI Refactoring Playbook

## Goal

- Move an existing screen onto the project's Controller-Presenter-View shape without losing serialized data or references.
- How to build a *new* screen: [[Knowledge/Guides/UI/UI Code Build Guide]] (required for UI code work). This note covers *migrating* an old one. Prefab and asset layout: [[Knowledge/Guides/UI/Unity UI Asset Layout and Troubleshooting Rules]].

Ported from the Empire at War vault on 2026-12-15. The Empire at War version was itself adapted from this project's UI Code Build Guide; only its migration order, setup rules and failure modes are new here. Base types checked against live source on that date.

## Responsibilities

| Piece | Type | Owns |
|---|---|---|
| `<Feature>Data` | ScriptableObject | Serialized configuration only; never runtime state. |
| `<Feature>Model` | Plain C# class | Runtime state and rules, raised as C# events (`InventoryModel`, `EquipmentModel`, `HealthModel`). |
| `<Feature>Service` | Plain C# behind an interface | Gameplay requests; no UI dependency, no UI creation. |
| `I<Feature>Presenter` | Interface | User intents the view may call (`IMainMenuPresenter`). |
| `<Feature>UiController : UiController` | Plain C# | Creates the view through `CreateUi<TUi>()`, implements the presenter, owns the view's lifecycle. |
| `<Feature>Ui : BaseUi` | MonoBehaviour | Rendering and input forwarding only. |

All pieces of one screen live in `Assets/Scripts/Ui/<Feature>/` and share its namespace.

## Implementation

1. Reproduce the current problem and record the screen's dependencies, prefab path, GUIDs and `AssetMappingData` key.
2. Create `<Feature>Data` first; copy every serialized value and reference through Unity tooling and compare.
3. Point `AssetMappingData` / Addressables at the new asset and verify the import before removing the old one.
4. Move runtime state into a plain C# `<Feature>Model`, constructor-injected.
5. Move gameplay calls into `<Feature>Service`. A UI-only "command" interface becomes `I<Feature>Presenter`.
6. Make the view a plain `BaseUi`; the controller supplies presenter, model and data before showing it.
7. Register data, model, service and controller in the owning scope; verify creation, input, events and disposal.

## Rules

- **Setup order:** `CreateUi<TUi>()` → `AssignPresenter` and other explicit setup → `Show()`. No view work before its setup calls.
- The view never resolves services itself: no `[Inject]` on `BaseUi` subclasses (none today; keep it that way).
- **Subscribe and unsubscribe symmetrically.** Whatever a view or controller subscribes in its start step it removes in its teardown. Controllers that create a view or subscribe to a model implement `IDisposable`.
- Model events, not polling: the view (or controller) observes the model's C# events; never `UnityEvent` (root `AGENTS.md` → Code Simplicity).
- Passive screens may have no presenter. Navigable screens implement `IUiRoute` ([[Knowledge/Architecture/UI/UI Route Navigation]]).
- Keep dictionary wrappers private; expose focused lookups.
- Never edit `.asset` YAML or `.meta` files by hand during a migration; use Unity APIs (root `AGENTS.md` → Unity Asset Persistence). Do not change the `Assets/AddressableAssetsData` structure.

## Verification Checklist

- [ ] The original bug reproduces before the change.
- [ ] The new data asset exists, and every serialized field and reference matches, before the old asset is removed.
- [ ] `AssetMappingData` and Addressables point to the new asset.
- [ ] The model holds no Unity serialization attributes; the service holds no UI code.
- [ ] Every subscription has a matching removal.
- [ ] The prefab root carries the concrete `<Feature>Ui`; its mapping key matches the class name.
- [ ] The owning scope registers data, model, service and controller.
- [ ] Scripts compile and the console shows no new related errors.
- [ ] In-game check (creation, input, model events, disposal) is queued in [[Work/User Acceptance Queue]]; agents do not run Play Mode.
- [ ] The diff contains no unrelated asset, scene or layout changes.

## Edge Cases

- **Deleting the old asset first** loses serialized values. Create, copy, compare, remap, then delete.
- **Moving mutable state into Data** turns a shared ScriptableObject into session state.
- **Leaving UI creation in a service** couples gameplay to UI lifetime.
- **Unrelated scene or scope errors** found during the migration: record them as blockers; do not widen the change.
- Open issues found while writing this note (`flag/issue`), not changed here:
  - `MainMenuUiController`, `SystemUiController` and `TravelUiController` create views but do not implement `IDisposable`. Next action: check each for subscriptions without teardown.
  - `Ui/Base/BaseUi.cs` declares both `IBaseUi` and `BaseUi`, and `Ui/Base/UiService.cs` declares both `IUiService` and `UiService`, which breaks one type per file (root `AGENTS.md` → C# File Organization).
  - Each `UiFactory.CreateUi` call leaves an undisposed child scope ([[Knowledge/Architecture/VContainer Lifecycle]] → Edge Cases).

## Files

- `Assets/Scripts/Ui/Base/` — `BaseUi`, `UiController`, `UiService`, `CustomButton`.
- `Assets/Scripts/Composition/Factories/` — `UiFactory`.
- `Assets/Scripts/Ui/Navigation/IUiRoute.cs`.

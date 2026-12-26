---
title: Clean Architecture Refactor Waves
type: plan
domains:
  - architecture
  - project-structure
  - character
  - enemy
  - ui
status: review
acceptance: pending-user
authority: advisory
updated: 2026-12-26
aliases:
  - Refactor Waves
tags:
  - work/plan
---

# Clean Architecture Refactor Waves

## Plan Contract

### Goal

Move `Assets/Scripts` (391 production files) from today's layer-first tree (`Components`, `Entities`, `Services`, `Ui`, …) to a feature-first tree with one-way module rules enforced by a test, in small waves. **Game behaviour stays identical** except the behaviour changes listed in W8, each approved and committed alone.

### Source Research and Decisions

- Method ported from Empire at War's finished refactor (`EmpireAtWarDocumentation/TODOs/Refactoring/Clean_Architecture_Refactor_Waves.md`, waves W0–W10) via [[Work/Plans/Vault Restructure and Engineering Guidance Migration]] Phase 7.
- Rules this plan applies: [[Knowledge/Rules/Code Rules]], [[Knowledge/Rules/Clean Architecture Checklist]], [[Knowledge/Rules/Runtime State Safety]], [[Knowledge/Architecture/VContainer Lifecycle]], [[Knowledge/Guides/Performance/Hot Path Protection]], [[Knowledge/Guides/Testing/Test Guidelines]].
- Live facts (2026-12-15):
  - 391 production `.cs` files; largest: `EnemyController` 1,270 lines, `Character` 1,065, `MovementComponent` 960, `EnemyActionExecutor` 792, `CameraService` 779.
  - One runtime assembly besides `Assembly-CSharp`: `SoulsLike.Character.Runtime` (10 files, `noEngineReferences: true`, no references). Its `rootNamespace` is `SoulsLike.Entities.Character.Runtime`.
  - VContainer is named in 65 files outside `Services/VContainer`; only 6 name `IObjectResolver` / `LifetimeScope` / `IContainerBuilder` (`CharacterFactory`, `EnemyFactory`, `BaseFactory`, `UiFactory`, `EntityRegistrationExt`, `VContainerExt`).
  - Namespaces do not follow folders: `Components/*` use `SoulsLike.Entities.Character.Components.*`; `Ui/System` uses `System.Ui`; `Ui/Base` uses `UI.Base`; five scopes and others use bare `SoulsLike`; `Utilities/Timer` uses `Prospector.Utility.Timer`.
  - `Mono.Cecil` 1.11.5 is already present as a package dependency (no new package needed for W0).
  - No jobs, Burst or pools exist; hot paths are listed in [[Knowledge/Guides/Performance/Hot Path Protection]].
- Reconciliation with existing plans (read in full 2026-12-15; source spot-checked):

| Plan | State | Role here |
|---|---|---|
| [[History/Completed Plans/Character Clean Architecture]] (Option A) | done; accepted 2026-12-25 | **Baseline.** Its pure `SoulsLike.Character.Runtime` and `Services/PlayerSession` stay. Finish its review before W2. Its "no artificial classes" rule bounds W6. |
| [[History/Completed Plans/Character Factory DI Refactor]] | done; accepted 2026-12-25 | **Prerequisite.** Validate in game, then close before W0. |
| [[History/Completed Plans/Enemy Factory DI Refactor]] | done; accepted 2026-12-25 | **Prerequisite.** Same as above. W4/W5 keep `IEnemyDespawnHandler` (Enemy) ← `EnemyDespawnHandler` (Composition) direction. |
| [[History/Superseded/Plans/Character Architecture and Readability Improvement]] | draft; phases 2, 3, 5 done by Option A | **Superseded** by Option A; phase 1 (ownership map) → W0-f, phase 4 (`Character.cs` navigation) → W6. |
| [[Work/Plans/Character Clean Architecture with Separate Domain and Application]] (Option B) | draft; "not selected" by Option A | **Optional input to W10** only if the user re-selects it. Not a prerequisite. |
| [[History/Superseded/Plans/Project Organization Remediation Plan]] | draft; asset and prefab moves largely done, script moves open | **Superseded for scripts**: its type-first targets contradict W4. Remaining asset items (`Settings/Enemy`, `Settings/Items`, root `Assets/Editor/Automation`, `Assets/Prototypes`) → W2. Spec rewrite → W9. |
| [[Work/Review/Architecture Lifecycle Remediation and Local Validation]] | in review; code done in W8 | **W8** (four fade, scene-request and spawn issues). |

### Assumptions and Non-Goals

- Agents never enter Play Mode. In-game checks go to [[Work/User Acceptance Queue]] at wave end.
- Serialized field names, Addressables keys, `AssetMappingData` keys, animator state and parameter names, and save keys never change in structural waves.
- No new runtime assemblies before W10. No networking, jobs or Burst work.
- Not a redesign of any system: W6 splits only where a class serves more than one actor.

### Success Criteria

- `DependencyDirectionTests` passes with an exception list that only shrank since W0.
- Every production type sits in the folder and namespace of its module (table below); `EveryProductionType_HasAModule` passes.
- Each wave's related Edit Mode fixtures pass; each wave's user checks are cleared.
- [[Knowledge/Architecture/Project Organization]] describes the feature-first tree and moves to `current`.

## Target Module Map

Proposal; open question 1 confirms it before W0.

```text
Assets/Scripts/
├── Core/          Model, Data, IObserver, Timer, Extensions (non-VContainer), EditorSerialization, IdGeneration
├── Gameplay/
│   ├── Entities/  BaseEntity: IEntity, ViewEntity, EntityLocator, shared entity contracts
│   ├── Character/ Character, PlayerController, PlayerSession, Runtime/ (SoulsLike.Character.Runtime)
│   ├── Enemy/     EnemyController, perception, selector, executor, spawning, catalog
│   ├── Combat/    hit resolution, defense, criticals, Health, Attack, Targeting
│   ├── Movement/  MovementComponent, ground probes
│   ├── Animation/ AnimatorComponent, animator parameters, state behaviours
│   ├── Equipment/ Equipment, Inventory, Items
│   └── World/     Interactions, Grace, Ladder, Elevator, Travel, Spawn
├── Ui/            Base, one folder per screen, UiService, popups, fade
├── Platform/      Assets, Audio, Camera, Input, Save, Storage, Scenes, Settings, Layer, Navigation, Rendering, Coroutines
├── Flow/          Scene entry points: CoreGameOrchestrator, GameOrchestrator, MainMenuOrchestrator
├── Composition/   Scopes, installers, factories (Character, Enemy, Ui, Base), VContainer extensions
├── Editor/        Editor tools and Edit Mode tests
└── Tests/         Runtime-assembly test suites
```

Namespaces: `SoulsLike.<Module>` and `SoulsLike.Gameplay.<Feature>` (for example `SoulsLike.Gameplay.Enemy`, `SoulsLike.Platform.Save`).

### Module Rules

`DependencyDirectionTests` reads compiled IL (method bodies and generic method arguments included) against `DependencyModules.txt`:

| Rule | Statement |
|---|---|
| R1 | `Core` names no other project module. |
| R2 | Only `Composition` names `Composition` types. |
| R3 | `Gameplay` names no `Ui`, `Flow`, `Platform/Save` or `Platform/Storage` type. Gameplay owns the interface; the outer module implements it. |
| R4 | `Platform` names no `Ui`, `Flow` or `Gameplay` type. |
| R5 | Only `Composition` and `Flow` name `Flow` types. |
| R6 | Outside `Composition`, VContainer appears only as entry-point interfaces (`VContainer.Unity` `IInitializable`, `IStartable`, `I*Tickable`) and `[Inject]`. `IObjectResolver`, `LifetimeScope`, `IContainerBuilder` only in `Composition`. |
| R7 | Types deriving `Model` name no `UnityEngine` type. |

- Allowed: anything → `Core`; `Gameplay` → `Platform` (except Save/Storage); `Ui` → `Gameplay`, `Platform`; `Flow` → `Gameplay`, `Ui`, `Platform`.
- Already compiler-enforced: `SoulsLike.Character.Runtime` references nothing and no engine.
- `DependencyExceptions.txt` only shrinks. A change that needs a new line stops and asks the user.

## Rules for Every Wave

- A commit is move / rename / delete only, or exactly one behaviour change. Never both.
- Every commit compiles (batch mode, or `unity command script recompile` with an open Editor). The branch is never left uncompilable.
- Moves keep `.meta` GUIDs: `Tools/Refactor/run_specs.sh <spec>` moves each file with its `.meta` while the Editor is closed, compiles in batch mode and commits per spec. Update the moved paths in `DependencyModules.txt` in the same commit range. Symbol renames go through Serena `rename_symbol`; then grep `#if` branches, `.md`, `.json` and `.asset` text.
- Rename hazards to check per rename: `AssetMappingData` UI keys resolved by class name (21 `CreateUi<T>` sites), Addressables keys built with `nameof`, animator state names used in code, `[SerializeReference]` types (`[MovedFrom]`), `SoulsLike.Character.Runtime` `rootNamespace`, editor tools that find types by name.
- Units in [[Knowledge/Guides/Performance/Hot Path Protection]] follow its guard rails.
- **Speed rules:** per step edit → recompile → fix → commit, no tests. Once per wave: `Tools/Tests/Run-EditModeTestsBatch.ps1` (Editor closed, preferred by the user) or `Run-EditModeTests.ps1` on the wave's fixtures + `DependencyDirectionTests`; fix failures in follow-up commits. One evidence block per wave (commit range, pass counts, open user checks).
- Test edits ride in the same commit as the code they follow.
- After each wave: tick its box, add the evidence block, queue user checks.

## Execution Plan

### Before W0 (user)

- [x] Close the prerequisites: in-game validation of [[History/Completed Plans/Character Factory DI Refactor]] and [[History/Completed Plans/Enemy Factory DI Refactor]] (spawn on NavMesh, activation order, two enemies isolated), and the Play Mode review of [[History/Completed Plans/Character Clean Architecture]]. Then tick their boxes and close them.
- [x] Commit or shelve the current uncommitted branch work (`fix/character-architecture`), so W0 starts from a clean, compiling commit and a fresh Graphify build.
- [x] Decide open questions 1–4. Approved by the user on 2026-12-15 with all defaults (see Decisions).

### Waves

- [x] **W0 — Safety net** (tests and tooling only; no production change)
  - W0-a `DependencyDirectionTests` in `Editor/Tests/Architecture/`: Cecil IL reader, source type scanner (every type declaration per file), `DependencyModules.txt` (folder prefix → module, today's folders mapped to target modules), `DependencyExceptions.txt` generated from the first run, failing on new and on stale entries. Writes `Logs/DependencyCheck/summary.txt`.
  - W0-b Rename-safety tests at the real load sites: every `CreateUi<T>` type resolves through `AssetMappingData` to a prefab whose root carries `T`; every `nameof`-keyed Addressables load resolves; every `[SerializeReference]` entry resolves.
  - W0-c Characterization: per-scope snapshot of registered entry points (`ProjectScope`, `CoreScope`, `CharacterScopeInstaller`, `EnemyScopeInstaller`); character and enemy prefab wiring.
  - W0-d Port `Tools/Refactor` (bulk folder / namespace / using moves through Unity) from Empire at War, adapted to this tree.
  - W0-e Test hygiene: fix `EnemyCatalogTests` exact count ([[Knowledge/Guides/Testing/Test Guidelines]]).
  - W0-f Ownership map per class (Readability plan phase 1) as `Research/Refactor Ownership Map.md`, from Graphify + Serena.
  - Verify: new fixtures pass; first exception count recorded. User: nothing.
  - **Evidence (2026-12-25, commits `188c55f2` and the W0 docs commit):** 13/13 Edit Mode tests pass in batch mode (`SoulsLike.Editor.Tests.Architecture`, `EnemyCatalogTests`). 428 types mapped, **55 exceptions**: R1 0, R2 3, R3 23, R4 10, R5 33, R6 0, R7 6 (an edge can break two rules). 33 of the 55 come from the game-state, combat-state and orchestrator contracts living in `Flow`; moving those contracts in W5 clears them. No open user checks.
  - Differences from the spec above: `[SerializeReference]` is not used in project code, so it has no test. The ownership map ([[Research/Refactor Ownership Map]]) is built from IL, not Graphify and Serena. The move tool was proven on a trial move of `Timer` and `Health` (11 files, 47 edited, compiled, GUIDs kept), then reverted.
- [x] **W1 — Dead code** (delete only). Serena reference checks + Graphify orphans; each deletion confirmed unused by source, prefabs and scenes. Known start: `AlertPopup` and `ShowAlertPopup` (no caller, no prefab; excluded in `AssetKeyTests`). Verify: compile; W0 fixtures. User: one play session of the main route.
  - **Evidence (2026-12-25, commits `df82bddc9`..`7a6e1a889`):** 185/185 Edit Mode tests pass in batch mode (architecture tests, `EnemyCatalogTests` and the fixtures of touched features). 424 types mapped (was 428), **55 exceptions** (unchanged); `ScopeRegistrations.txt` unchanged. Open user check: one play session of the main route.
  - Proof per deletion: compiled IL of runtime, Editor and test assemblies, text search including `#if` branches and strings, script GUID and serialized method names in assets, and Serena.
  - Deleted types: `AlertPopup` (with `ShowAlertPopup`), `CoroutineService` and `ICoroutineService`, `FileService`. Deleted commented-out code in `SharedSceneScope` and `IEntityComponent`.
  - Deleted members: `AnimatorComponent.CopyStateFrom`; `OnLoop` and `LoopIndex` of the animator receiver; `EquipmentSlotCatalog.GetGroup`; `EquipmentComponent.IsEquipped`; `TryGetEntry` of the inventory; `MovementComponent.HorizontalSpeed` and `JumpTime`; `Character.InventoryComponent`; `CharacterActionStateMachine.EnterCritical`; public `EnemyActionExecutor.CompleteTurn()`; `EnemyActor.Transform`; `LadderView.Entity`; `CameraService.GetPitch` and `GetRay`; `Surfaces` and `NavMeshes` of the NavMesh service; `IAssetService.LoadComponent`; `SaveStore.Load`; `PlayerSpawnPositionProvider.SpawnRotation` and `SetSpawnPoint`; `ITargetingService.TargetChanged`; `CustomButtonMapping.Editor_GetMappings`; `OnGuiFpsCounter.ResetMinMax` and `SetVisible`; `InventoryViewStateController.CycleState`; `EquipmentSlotUI.IsEmpty`; `SettingsOptionUi.SetVisible`; `LevelUpUiFormatter.DEFAULT_TEXT_COLOR_HEX`; eight unread private fields.
  - Kept, user decides (no caller, but tied to authored data or an unfinished feature): `InventoryItemSO` (asset menu entry, no asset); the equipment picker (`ShowPicker`, `HidePicker`, `CancelPicker`, `CloseEquipment`); music, SFX and mute calls of `AmbienceSystem`; `CameraService.SetZoom`; focus calls, `ApplyStatUpdate` and `Character.Revive`; weapon infusion and `InventoryInstanceState` upgrades; `CharacterSpawnService.PrepareRespawn` and `WipeSave`; icon and extra-text calls of `CustomButton` and `CustomButtonToggle`.
  - Kept, serialized values nothing reads: `SoundForgetSeconds`, `ReturnHysteresis`, `PreferredRangeMax` and `WaitSeconds` in `EnemyBehaviourProfile`; the damage, stamina and block/parry getters of `CharacterActionDefinition`; unread `[SerializeField]` fields in `Character`, `EnemyActor`, `PlayerHudUi`, `InventoryUi`, `InventorySlotUI`, `EquipmentUi` and `LevelUpUi`.
  - Kept for W5 (contracts): interface members with no caller that test fakes implement: `SwitchAngle`, `GetCurrentSettings`, `GetSceneType`, `CurrentSettings`, `DeleteAll`, `HasData`, `SaveBindingOverrides`, `CloseInventory`; also data fields that are written but never read (`MeleeHitResult`, `DamageRequest`, `EquipmentSlotChange`).
- [x] **W2 — Core, Composition and assets** (move only). `Model/`, `Utilities/`, `Services/IdGeneration` → `Core/`; `Services/VContainer`, `Services/Factory`, `CharacterFactory`, `EnemyFactory`, `UiFactory`, `EntityRegistrationExt`, `VContainerExt` → `Composition/`. Remaining asset items from the Project Organization plan: `Settings/Enemy`, `Settings/Items` → `Settings/Data/`; `Assets/Editor/Automation` → `Scripts/Editor/Automation`; decide `Assets/Prototypes`. Verify: VContainer scope tests; dependency test. User: boot to main menu, load `DefaultLocation`.
  - **Evidence (2026-12-25, commits `73b3c071`..`ae593e05`):** 38/38 Edit Mode tests pass in batch mode (architecture 10, scopes 4, fixtures that load the moved settings 24). 424 types mapped, **55 exceptions** (both unchanged); `ScopeRegistrations.txt` unchanged. All 55 moved `.cs` and `.asset` files kept their GUIDs. Open user check: boot to main menu, load `DefaultLocation`.
  - Layout: `Core/` holds `Model`, `Data`, `IObserver`, `Extensions/`, `Timer/`, `EditorSerialization/`, `IdGeneration/`. `Composition/` holds `Scopes/`, `Installers/`, `Factories/` (with `EnemyDespawnHandler`), `Extensions/`.
  - Differences from the spec above: `IObserver` also moved to `Core`, per the module map. `73b3c071` fixes `feature_move.py`: a move that kept its namespace still rewrote qualified names in other files. The empty `Assets/Editor/Automation/ProBuilder` and the emptied `Assets/Editor` are gone. No `EnemyScopeInstallerTests` exists; `ScopeRegistrationTests` covers that installer.
  - `Assets/Prototypes`, user decides: at the end of W2 it held one file, `ProBuilder/Specs/combat-traversal-graybox.json`. Since the ProBuilder plan commits `28799854`..`7a39cc16` it also holds the generated ProBuilder scenes, their metadata and a smoke spec. Recommendation: keep it until [[Work/Plans/ProBuilder Integration and Agent Skills]] closes; delete the folder if that plan is dropped.
- [x] **W3 — Renames in place** (rename only). Namespaces `System.Ui`, `UI.Base`, bare `SoulsLike`, `Prospector.Utility.Timer`, `SoulsLike.Entities.Character.Components.*` → their target module names; asmdef `rootNamespace` aligned. Type renames only where the role word is wrong ([[Knowledge/Rules/Code Rules]] → Naming). Verify: W0-b rename-safety tests. User: open every menu screen once.
  - **Evidence (2026-12-25, commits `07a66209`..`c01ebf53`):** Edit Mode tests pass in batch mode: `AssetKeyTests` first (3/3), then architecture, scopes, `EnemyCatalogTests`, `CharacterActionStateMachineTests` and `PrototypeLevelBuilderTests` (54/54), then the fixtures of every renamed feature (267/267). 424 types mapped, **55 exceptions** (both unchanged). `DependencyExceptions.txt` holds the same 55 entries under their new names; `ScopeRegistrations.txt` stores short names and did not change. Every commit compiled in batch mode. Open user check: open every menu screen once.
  - Namespaces now: `SoulsLike.Core`; `SoulsLike.Composition`; `SoulsLike.Flow`; `SoulsLike.Gameplay.` + `Entities`, `Characters`, `Enemy`, `Combat`, `Movement`, `Animation`, `Equipment`, `World`; `SoulsLike.Platform.` + `Assets`, `Audio`, `Cameras`, `Input`, `Layer`, `Navigation`, `Rendering`, `Save`, `Scenes`, `Settings`, `Storage`; `SoulsLike.Ui.` + one per screen folder, `Base`, `Fade`, `Popups`, `SystemMenu`; Editor tools `SoulsLike.Editor`, `SoulsLike.Editor.Automation`, `SoulsLike.Editor.Ui`. `SoulsLike.EditorTools` is gone. `SoulsLike.Character.Runtime` keeps its assembly name; its `rootNamespace` is `SoulsLike.Gameplay.Characters`.
  - Three namespaces differ from their module name, because the module name would hide a type: `Gameplay/Character` → `Characters` (hides the `Character` type from other Gameplay features), `Platform/Camera` → `Cameras` (hides `UnityEngine.Camera`), `Ui/System` → `SystemMenu` (hides the .NET `System` namespace in all UI code). Folder and module names stay.
  - Types that had no namespace now have one: `ColorConverter`, `Vector3Converter`, `AgentTestSafetyCommands`, and the generated `ProjectInputActions` (set through `wrapperCodeNamespace` in its import settings).
  - No type was renamed. Listed for the user: `IObserver` in `Core` and in `Gameplay.Animation` share a name with each other and with `System.IObserver`; `ScalingGrade` exists in `Gameplay.Equipment` and `Ui.Inventory`; the `*Command` family in `Gameplay.Entities` (13 types) are entity components, not commands; `CameraService`, `UiService` and `EnemyService` are MonoBehaviours named `*Service`; `AmbienceSystem` is a plain class named `*System`.
  - Serialized assets: scripts resolve by GUID, so no asset changed. 306 `m_EditorClassIdentifier` lines in 84 assets still show old names; Unity rewrites each line when it next saves that asset. No project type name is stored in `m_TargetAssemblyTypeName` or `[SerializeReference]` data.
  - `c852fa02` fixes `feature_move.py`: it read a namespace segment as a type name and added unused `using` lines; `c2e740e7` removed those lines.
- [x] **W4 — Feature folders** (move only, one feature per commit): Gameplay/Entities → Character → Enemy → Combat → Movement → Animation → Equipment → World → Ui → Platform → Flow. Verify per wave end: all related fixtures + dependency test. User: main route, one enemy fight, ladder, elevator, grace rest, inventory.
  - **Evidence (2026-12-25, commits `4e7aea06`..`2a090795`):** 318/318 Edit Mode tests pass in batch mode (54 architecture, scope, `EnemyCatalogTests`, `CharacterActionStateMachineTests` and `PrototypeLevelBuilderTests`, then 264 in the fixtures of every moved feature). The standalone scene loading harness passes 10/10. 424 types mapped, **55 exceptions** (both unchanged); each type keeps its module and its users. `DependencyExceptions.txt` and `ScopeRegistrations.txt` did not change. Every commit compiled in batch mode. Open user check: main route, one enemy fight, ladder, elevator, grace rest, inventory.
  - GUID check: 754 `.cs`, `.asset` and `.asmdef` files that existed at `e45d619f` compared, 270 of them moved, 0 mismatches. No folder GUID is referenced by an asset.
  - Tree: `Core/`, `Composition/`, `Flow/` (`Core`, `Game`, `MainMenu`), `Gameplay/` (`Entities`, `Character`, `Enemy`, `Combat`, `Movement`, `Animation`, `Equipment`, `World`), `Platform/` (12 services), `Ui/` (21 folders), `Editor/`, `Tests/`. `Components`, `Entities`, `Interactions`, `Items`, `Orchestrators`, `Rendering` and `Services` are gone. In `DependencyModules.txt` folder = module on every line.
  - Path strings fixed in the move commits: `WorldConfigurationTests`, `ElevatorConfigurationTests`, `SceneLoadingHarness.csproj`, `.graphifyignore`, the generated header of `ProjectInputActions.cs`, `docs/ui-ai/PENPOT_FLOW_PROJECT_AUDIT.md` and live vault notes.
  - Differences from the spec above: `Ui` was already feature-first, so its commit moves only `UiService`, `FadeService` and `GenericPopupService` in, and the three button editor files out to `Editor/Ui`. The two empty `Editor` folders under `Ui/LockOn` and `Ui/PlayerHud` are deleted. The grace files of `Interactions` sit in `World/Grace`, per the module map.
- [x] **W5 — Contracts** (signatures, no behaviour change): consumer-owned interfaces at module boundaries; move each interface to the module that calls it; shrink the exception list.
  - **Evidence (2026-12-25, commits `9cf818ee`, `fef6e593`, `b53f6639`..`444e06e4`):** 318/318 Edit Mode tests pass in batch mode on the URP project (the same 54 and 264 selections as W4). The standalone scene loading harness passes 10/10. 426 types mapped, exceptions **55 → 13**: R1 0, R2 3 → 0, R3 23 → 0, R4 10 → 7, R5 33 → 0, R6 0, R7 6 → 6. Every commit compiled in batch mode. Open user check: input, combat reactions, pickups, world interactions, save and resume.
  - Contract owners: game-state, combat-state, `ISaveService` and `IStorageRegistry` → `Core`; `ICharacterFactory` → `Flow/Core`; `IEnemyFactory` → `Gameplay/Enemy`; `IUiFactory` → `Ui/Base`; `IItemAcquisitionHud` → `Gameplay/World/GroundItems`, implemented by `PlayerHudUiController`.
  - `ScopeRegistrations.txt` changed on two lines: `CharacterFactory` and `EnemyFactory` in `CoreScope` register as their interface.
  - Deleted: the uncalled members listed under W1, the unread fields of `MeleeHitResult` and `DamageRequest`, `PlayerSessionInput`, `IPlayerSession`. `EquipmentSlotChange` is unchanged.
  - The 13 exceptions left: `CameraService` → entities (5), preview render → `AnimatorComponent` (2), models that use `UnityEngine` (6).
  - Validation gaps: no Play Mode run and no player build.
  - Character simplification step 1 — one input struct: `PlayerInputReader.Read` / `ReadMovementOnly` return `CharacterInputFrame`; `PlayerSessionCoordinator.Submit` takes it directly; delete `PlayerSessionInput` and the 18-field copy. Verify: `CharacterActionStateMachineTests`, `CharacterScopeInstallerTests`.
  - Character simplification step 4 — drop `IPlayerSession` (one implementation; network seam not needed yet): `PlayerController` depends on `PlayerSessionCoordinator`; update the `CharacterScopeInstaller` registration and `CharacterScopeInstallerTests` (asserts the `IPlayerSession` registration). Reintroduce an interface when a second controller (network, AI) exists.
- [x] **W6 — Class splits** (one class per step, structure only, only where a class serves two actors): `EnemyController` (goal owners per [[Knowledge/Rules/Enemy AI Change Rules]] rule 3), `Character` (navigation per Readability phase 4), `MovementComponent`, `CameraService`. Respect Option A's "no artificial classes".
  - **Evidence (2026-12-25, commits `24c19ff9`, `1aac4575`):** 318/318 Edit Mode tests pass in batch mode (the same 54 and 264 selections as W5). Before each commit its related fixtures passed: 79/79 for `EnemyController`, 99/99 for `Character`. The standalone scene loading harness passes 10/10. 430 types mapped (was 426), **13 exceptions** (unchanged: R4 7, R7 6). Open user check: enemy fight, patrol, search, return home, ladder chase; player actions.
  - `EnemyController`, split (`24c19ff9`): 1,268 → 628 lines. Combat tuning, search and patrol routes change for different reasons, and each owns its own state. New types in `Gameplay/Enemy`: `EnemyCombatGoal` (spacing, attack pacing, running attack, ladder approach), `EnemySearchGoal`, `EnemyPatrolGoal`, and `EnemySteering` (the one home of the stationary and locked-facing limits that all goals use).
  - The controller keeps the tick order, the goal choice and transitions, reactions, leash checks and event subscriptions. Dormant, investigate, return home and death stay there: each is a few lines or holds only transitions.
  - `ScopeRegistrations.txt` gained four lines in `EnemyScopeInstaller`: `EnemySteering`, `EnemyCombatGoal`, `EnemySearchGoal`, `EnemyPatrolGoal`. None is an entry point, so the entry-point order is unchanged. `EnemyTimingTests` reads the moved timers from their new owners.
  - `Character`, not split (`1aac4575`): it stays the one facade, as Readability phase 4 asks. `Tick` and `OnAnimationStateChanged` are now short lists of named private steps in the old order; `Execute` sits above the `Start*` methods it calls.
  - `MovementComponent`, not split: one actor, the player's motor. Jump, roll, ground probe and collisions write the same velocity, grounded state and `CharacterController`; a ground-probe class would only cut lines.
  - `CameraService`, not split: one actor, the player camera. Free look, lock-on and follow write the same yaw, pitch, rig blend and tweens, so a split would give that state two writers. It would also move the five entity exceptions to a new type, not remove them. They go only when gameplay passes the lock-on snapshot in, which is a contract change.
  - Validation gaps: no Play Mode run, no player build, no profiler capture. No test drives `EnemyController.Tick` or the goal classes through a fight; equivalence rests on a line comparison of old and new code.
- [x] **W7 — Dedupe** (move only): helpers and rules that exist twice and already agree.
  - **Evidence (2026-12-25, commits `0620f413`..`7e634085`):** 319/319 Edit Mode tests pass in batch mode (the 54 and 264 selections of W6, plus one new test for the equipped weight). Each commit compiled and passed its related fixtures first. The standalone scene loading harness passes 10/10. 427 types mapped (was 430), **13 exceptions** (unchanged: R4 7, R7 6). Open user check: player actions and pause, inventory, equipment and status values, graphics settings.
  - Step 2, done (`0620f413`): `PlayerSessionCoordinator` holds the pending input and ticks the actor in its own `PostTick`; the gates are the same code. No other class in the project is an `IPostTickable`, so the frame order is unchanged.
  - `ScopeRegistrations.txt`, `CharacterScopeInstaller` only: the `CharacterActorTick` line is gone, and `PlayerSessionCoordinator` gained `IPostTickable`.
  - Merged, identical results:
    - `IObserver<T>` → `Core` (`1629b3ac`).
    - `ScalingGrade` → `Gameplay/Equipment` (`3f33f648`): same names and values 0–6; no asset uses `InventoryItemSO`.
    - `FormatScaling` (`3ef616e9`) and the requirement field (`1989f54d`) of the inventory and equipment screens → `ItemDetailsUi`.
    - Equipped weight, three copies → `EquipmentComponent.CalculateEquippedWeight` (`ec7c7c55`).
    - Equip load limit, three inline copies → `CharacterProgressionRules.CalculateProjectedEquipLoad` (`fe92b963`).
    - Display mode lookup → `SettingsDataUtility.Contains` (`93ab9a16`).
    - `EnemyPerception.HasLineOfSight`: the public overload had no caller, deleted (`5c45c966`).
    - Editor only: the `DefaultLocation` scene list → `LocationBakeTool.AllScenes` (`3f856f45`); folder creation → `AssetFolders.Ensure` (`7e634085`).
  - Not merged, behaviour differs (W8 candidates, user decides):
    - `ResolveDefense`: `ParryWindowStateBehaviour` throws a named `InvalidOperationException` when the component is missing; `PlayerMeleeAttackStateBehaviour` returns null and fails at the caller.
    - `FitContentToRoot`: `LevelUpUi` returns silently when `contentRoot` or the root is missing; `StatusUi` fails.
    - Trailing health bar: `PlayerHudUi.StatBar` skips a missing image; `EnemyHealthBarUi` fails. The fill math is the same.
    - `EnsureFolder(parent, child)` in `GroundItemPrefabBuilder` creates one level and needs the parent; `AssetFolders.Ensure` creates every missing level.
  - Not merged, same result today but different owners: `GetHitTrigger` and the hit trigger names (player and enemy use separate animator controllers); the ladder animator of `AnimatorComponent` and the fallback in `LadderClimber`, for the same reason; `RegisterObserver` / `UnregisterObserver` in `CombatStateNotifier` and `CoreGameOrchestrator` (different observer types); `OnStateExit` of `EnemyActionStateBehaviour` and `EnemyMultiHitActionStateBehaviour` (five report calls; sharing them needs a new executor method).
  - Not merged, too small: one-line bodies such as `FormatWholeNumber` (level up, status), `ResolveExecutor` (five enemy state behaviours), and the index lookups of the four item databases.
  - Validation gaps: no Play Mode run, no player build, no profiler capture. No test runs `PlayerSessionCoordinator.PostTick`, the three screen controllers or the bake tools; equivalence rests on comparing the old and new code.
  - Character simplification step 2 — fold `CharacterActorTick` into `PlayerSessionCoordinator`: the session keeps the pending `CharacterInput` and runs the actor in its own `IPostTickable.PostTick`, so the actor still runs in the PostTick phase. Delete `CharacterActorTick` and its `CharacterScopeInstaller` registration. Keep the PostTick gates unchanged in this step (they move in W8). Verify: `CharacterScopeInstallerTests`, `CharacterActionStateMachineTests`; [[Knowledge/Guides/Performance/Hot Path Protection]] H1/H2 guard rails.
- [x] **W8 — Behaviour changes** (one per commit, each user-approved and accepted in game):
  - **Approval (2026-12-25, user):** "Approve all seven" and "Run items 1–7, one commit each, queue an in-game check per item".
  - **Evidence (2026-12-25, commits `aeece797`..`ccc7e7d4`):** 351/351 Edit Mode tests pass in batch mode: the W7 selections of 54 and 265 plus 32 new tests. The standalone scene loading harness passes 10/10. 432 types mapped (was 427). Exceptions **13 → 8**: R4 7 → 2, R7 6 → 6. `ScopeRegistrations.txt` did not change. No serialized asset changed. Each commit has its own check in [[Work/User Acceptance Queue]].
  - **Evidence for item 3 (2026-12-25, commits `824a809a`..`826828c9`):** 356/356 Edit Mode tests pass in batch mode: the selections of 57 and 294 plus 5 new tests. The standalone scene loading harness passes 10/10. 434 types mapped (was 432), exceptions still 8. `ScopeRegistrations.txt` gained one line: `GameplayClock` in `ProjectScope`. No serialized asset changed. No item is open; the in-game checks are in [[Work/User Acceptance Queue]].
  - Item 1, done — details and contracts in [[Work/Review/Architecture Lifecycle Remediation and Local Validation]]: fades cancel their awaiter (`aeece797`); spawn requests are rejected during a transition (`6eb47b26`); the grace checkpoint is saved after the character exists (`27dd8a36`); respawn loads the last grace's scene (`cb27f011`).
  - Item 2, done:
    - `62cfbff1`: a screen's child scope is a child of the screen, so both are destroyed and disposed together. Test: `UiFactoryTests`.
    - `3eb8e77f`: `CharacterFactory` and `EnemyFactory` dispose the new scope when creation throws, and the exception still propagates. Tests: `EntityFactoryFailureTests` (2).
  - Item 3, done. **Decision (2026-12-25, user):** "Clock A — One injected clock that stops only during scene loads; saves nothing".
    - Clock (`824a809a`): `IGameplayClock` in `Core/Timer`, `GameplayClock` in `Platform/Scenes`, one registration in `ProjectScope`. It starts at zero, only moves forward, and holds while `ISceneService.IsLoadingScene` is true. Rules: [[Knowledge/Rules/Code Rules]] → Time.
    - All 22 direct call sites switched: enemy 11 (`bf2a4414`), ladder 5 and elevator 2 (`db7f36f6`), `Character` 1 and `CriticalAttackController` 3 (`826828c9`). `826828c9` also switches four timers that read `Time.time` through the `Timer` default: jump, roll and fall grace in `MovementComponent`, and the contextual attack window in `AttackComponent`.
    - Left on `Time.time`: the footstep timer in `CharacterAudioComponent`, through the `Timer` default (audio cue spacing).
    - Behaviour change: gameplay timers no longer advance during a scene load. The world still runs behind the menu, and so do its timers.
    - Tests: `GameplayClockTests` (4) and the roll cooldown in `MovementComponentRollContractTests` (1). `EnemyTimingTests` now checks the exact post-action delay from the clock.
    - Gaps: no Play Mode run or profiler capture. No test drives the ladder action, elevator lever, backstab, jump, fall grace, contextual attack or enemy reaction timers with the clock.
  - Item 3, choices considered before the decision:
    - What "pause" means. `GameState.Paused` does not stop the world: enemies keep fighting and the player can walk, and nothing sets `Time.timeScale`. A clock that stops in `Paused` would freeze enemy cooldowns, attack pacing, ladder actions and elevator levers while everything else moves.
    - What "save" must keep. No save data holds a timestamp today, and every object that owns a gameplay timer is rebuilt on a scene load.
    - Option A (recommended): one injected clock that stops only during a scene load and saves nothing. The 22 call sites get one replaceable source and tests; play in the menu stays as it is.
    - Option B: opening the menu stops the whole world and the clock with it. This is a game design change (the player can no longer walk in the menu).
    - Option C: option A plus saved elapsed play time, for timers that must survive quitting. No current feature needs it.
  - Item 4: the bake tool logs a failed progress write (`3c03df33`; no test, private Editor code). The `IDisposable` part needs no change: `MainMenuUiController`, `SystemUiController` and `TravelUiController` subscribe to nothing, and their views remove their own listeners in `OnDestroy`. An empty `Dispose` would do nothing.
  - Item 5, done (`e9bfe5fe`): `PlayerInputGate` decides `None`, `MovementOnly` or `Full` once per frame, called from `PlayerSessionCoordinator.ReadInput`. `PostTick` and `PlayerController.Tick` no longer check. Tests: `PlayerInputGateTests` (14).
    - Accepted risk: a death, pause or input block between `Tick` and `PostTick` still gets that one frame of input.
    - Side effect: pausing while dead, blocked or on a ladder now also resets the sprint hold.
  - Item 6, done (`a7ad4356`): gameplay passes `CameraLockOnTarget` (id, position, lock point) into `ICameraService`; a null target releases the lock-on. The five `CameraService` → entities exceptions are gone. Tests: `CameraServiceLockOnTests` (2).
  - Item 7, done; every reference is assigned in the shipped prefabs:
    - `6de15252`: `ParryWindowStateBehaviour.ResolveDefense` drops its pre-check and named exception, like the melee state. A missing component fails with a null reference. No new test.
    - `212f1196`: `LevelUpUi` and `StatusUi` share `ReferenceResolutionFitter`; a missing content root fails. Tests: 4.
    - `cfa91a93`: the HUD bars and the enemy bar share `TrailingFill`; a missing HUD image fails. Tests: 3. `StatBar.currentFill` and `trailingFill` were runtime values stored in the prefab (all 1); Unity drops those lines at the next save.
    - `ccc7e7d4`: `GroundItemPrefabBuilder` uses `AssetFolders.Ensure`. No test, Editor menu tool.
  - Validation gaps: no Play Mode run, no player build, no profiler capture. No test runs `PlayerSessionCoordinator`, the respawn path inside one scene, or a scope that is disposed on a real `Destroy`.
  - The four issues of [[Work/Review/Architecture Lifecycle Remediation and Local Validation]].
  - `UiFactory` child-scope leak; factory cleanup on failed creation ([[Knowledge/Architecture/VContainer Lifecycle]] → Edge Cases).
  - Game clock replacing gameplay `Time.time`; stops for loads only, by the decision above ([[Knowledge/Rules/Code Rules]] → Time).
  - Empty `catch` in `Editor/LocationBakeTool.cs`; missing `IDisposable` on three UI controllers.
  - Character simplification step 3 — one gameplay-input gate: `PlayerSessionCoordinator` decides once per frame (alive, input blocked unless on a ladder, Idle or Paused; Paused → movement only, nothing on a ladder). Remove the re-check from the folded PostTick step and the `IsPaused` / `CanReadGameplayInput` branching from `PlayerController.Tick`. Behaviour risk: the gate is no longer re-evaluated between Tick and PostTick (death, pause or input block arriving in that window). User check: pause and unpause mid-attack and mid-roll, die during an attack, pause while on a ladder.
- [x] **W9 — Rules and docs**: rewrite [[Knowledge/Architecture/Project Organization]] feature-first and mark it `current`; add the module map and R1–R7 to root `AGENTS.md`; register a `module-rules` context key; close superseded plans; update architecture notes' paths.
  - **Evidence (2026-12-25, commits `38de8b27`..`be878c7a` and the W9 docs commit):** documentation only; no code, asset or test data changed, and no Unity run.
  - Rules: [[Knowledge/Architecture/Project Organization]] is rewritten from the live tree, `current` and `required`. Root `AGENTS.md` has a new `Module Map and Rules` section and a routing row. The registry has the key `module-rules` (39 keys, no duplicates; every registered heading exists).
  - Superseded plans: both plans named in Decisions 4 were already in `History/Superseded/Plans/` with `status: superseded` and a closure note. Nothing to change.
  - Stale references in live notes, `AGENTS.md`, `.agents` and `docs` (old folders, old namespaces, names deleted in W1–W7): 10 lines before, 2 after. The two left are correct: a GitHub link pinned to an old blob, and a finished phase entry.
  - A second check compared every path and code name in those notes with the tree. It found more: the `MeleeHitResult` fields in Hitbox System, the `SaveStore` path, three UI notes that named `CharacterFactory` instead of `CharacterScopeInstaller`, the owner of `HandleLockOnInput`, and the Parry row in Character System. `.agents/skills` had no stale script path.
  - Marked for review, not settled: most camera numbers in [[Knowledge/Game Design/Systems/Locomotion and Camera]] differ from `CameraService`; [[Knowledge/Architecture/Systems/Layer Service]] promises checks the code does not make; [[Knowledge/Architecture/Codebase Statistics]] is a snapshot from before the move.
  - Left as is: `Research/` and `History/`, which are dated evidence. [[Work/Plans/Vault Restructure and Engineering Guidance Migration]] is `done` but still in `Work/Plans/`; it is not a superseded plan, so moving it is a separate step.
  - Guidance extracted: [[Knowledge/Rules/Code Rules]] (namespace names that hide types, comparing failure paths before a merge, when to split a class) and [[Knowledge/Architecture/Project Organization]] (interface ownership, moves and renames, exception list).
- [x] **W10 — Assemblies** (approved per module): add an `.asmdef` for a module only when its exception count is zero (likely first: `Core`, then `Gameplay/Enemy`). Option B's `Gameplay/Domain` assembly is decided here if the user re-selects it.
  - **Approval (2026-12-25, user):** "Approve Core — Add an asmdef for Core only, compile and test, then ask about the next module".
  - **Evidence for `Core` (2026-12-25, commits `3b3e6fed`..`f3a95a48`):** the Editor compiles with 0 errors. 356/356 Edit Mode tests pass in batch mode: the selections of 57 and 299. The standalone scene loading harness passes 10/10. 434 types mapped and 8 exceptions, both unchanged. `ScopeRegistrations.txt` did not change. No existing asset changed.
    - `3b3e6fed`: `SoulsLike.Core.asmdef`, `autoReferenced`, empty reference list. `Core` uses only .NET and `UnityEngine`; it has no `UnityEditor` code and no `#if`. No other asmdef needed a reference: `SoulsLike.Character.Runtime` does not use `Core`, and `Core` does not use it.
    - `f3a95a48`: the architecture tests found `Assembly-CSharp` through `Core.Model`, so they mapped only 10 types after the split. They now read all three production assemblies and scan the `Core` folder.
    - Exceptions: none is in `Core`. The 6 R7 lines are models in `Gameplay/Combat`, `Gameplay/Movement` and `Platform/Scenes`.
    - Serialization: no asset holds a managed reference or a type name of a `Core` type, no asset uses a `Core` script directly, and no code finds a `Core` type by assembly name.
    - Gaps: no player-scripts compile (the repo has no batch tool for it), no player build, no Play Mode run. The user check is in [[Work/User Acceptance Queue]].
  - **Approval (2026-12-25, user):** "Approve Platform — Clear its 3 exception lines, then add one Platform asmdef; compile and test".
  - **Evidence for `Platform` (2026-12-25, commits `e4a5005e`..`0f7d0e73`):** the Editor compiles with 0 errors. 357/357 Edit Mode tests pass in batch mode: the selections of 58 (57 and one new test) and 299. The standalone scene loading harness passes 10/10. Exceptions went from 8 to 5. 435 types mapped: 434 and the new `IPreviewTarget`. `ScopeRegistrations.txt` did not change. No existing asset changed.
    - Survey of the compiled references: `AnimatorComponent` was the only project type outside `Core` that `Platform` used. It does not use `SoulsLike.Character.Runtime`.
    - `e4a5005e` (R4, 2 lines): `Platform/PreviewRender` owns `IPreviewTarget` (`SetGrounded`), and `AnimatorComponent` implements it. `SetupPreview<T>` clones the component as before. New test: `PreviewRenderServiceTests`.
    - `54a8c45f` (R7, 1 line): `SceneService` passes the path of the active scene, and `SceneModel` calls the existing `SceneData.GetSceneByPath`. `GetSceneById` is gone from the model, the data and the harness double.
    - `0f7d0e73`: `SoulsLike.Platform.asmdef`, `autoReferenced`. References: `SoulsLike.Core`, `UniTask`, `Unity.Addressables`, `Unity.AI.Navigation`, `Unity.Cinemachine`, `Unity.InputSystem`, `Unity.RenderPipelines.Core.Runtime`, `Unity.ResourceManager`, `UnityEngine.UI`, `VContainer`. DOTween and Newtonsoft are auto-referenced DLLs. No other asmdef needed a reference.
    - Same commit: `AssetKeyTests` and `ScopeRegistrationTests` searched one assembly for registered types and failed after the split. They now search all production assemblies.
    - `UnityEditor` code is only in `SceneReference.cs`, inside `#if UNITY_EDITOR`.
    - Serialization: no asset holds a managed reference or an assembly-qualified name of a `Platform` type. Prefabs, scenes and data assets reference the scripts by GUID, which did not change.
    - Gaps: no player build and no Play Mode run. `Platform` alone also compiles without `UNITY_EDITOR` and the `UnityEditor` DLLs; this is an approximation of a player compile. Addressables content built before `0f7d0e73` stores the old assembly name, so rebuild it before using it (`Use Existing Build`, or an old player).
    - Found, not changed: nothing calls `IPreviewRenderService`, no scope registers it, and no prefab or scene holds a `PreviewRenderService`. The user chose to delete it on 2026-12-26: `41c7f351` removes the service, `IPreviewTarget`, their test, the unused field of `SharedSceneScope` and the `UnityEngine.UI` reference of `SoulsLike.Platform.asmdef`. 376/376 Edit Mode tests pass in batch mode: the selections of 68 (64, minus the preview test, plus 5 ramp cases of `PrototypeLevelBuilderTests`) and 308. The standalone scene loading harness passes 10/10.
  - **Approval (2026-12-26, user):** "Approve Gameplay — Clear the 5 model exception lines, then add one Gameplay asmdef; compile and test".
  - **Evidence for `Gameplay` (2026-12-26, commits `514e6c50`..`daac0094`):** the Editor compiles with 0 errors. 365/365 Edit Mode tests pass in batch mode: the selections of 58 and 307 (299 and 8 new test cases). The standalone scene loading harness passes 10/10. Exceptions went from 5 to 0. 435 types mapped, unchanged. `ScopeRegistrations.txt` did not change. No existing asset changed.
    - Survey of the compiled references: `Gameplay` uses no `Ui`, `Flow` or `Composition` type, no code from `Assembly-CSharp-firstpass`, no DOTween, no third-party code and no `UnityEditor` code.
    - `514e6c50` (R7, 1 line): `CombatDefenseModel` uses `Math.Max` and `Math.Min` instead of `Mathf`.
    - `5f5c251c` (R7, 1 line): `HealthModel` uses `Math.Max` and `Math.Clamp`. New tests: `HealthModelTests` (2).
    - `6af63416` (R7, 3 lines): `IMovementData` gives the ground mask as an `int` and the acceleration curve as `EvaluateSpeedChangeRate(time)`. `MovementData` keeps the serialized `LayerMask` and `AnimationCurve`; `MovementModel` forwards the call, so each evaluation costs two more calls and no allocation. New tests: `MovementModelTests` (6 cases).
    - `daac0094`: `SoulsLike.Gameplay.asmdef`, `autoReferenced`. References: `SoulsLike.Character.Runtime`, `SoulsLike.Core`, `SoulsLike.Platform`, `UniTask`, `Unity.AI.Navigation`, `Unity.InputSystem`, `VContainer`. No other asmdef needed a reference. `SoulsLike.Character.Runtime` stays a separate nested assembly and references nothing.
    - Same commit: the architecture tests read the new assembly, and five `EnemyRuntime` fixtures look up gameplay types in `SoulsLike.Gameplay` instead of `Assembly-CSharp`.
    - Serialization: no asset holds a managed reference or an assembly-qualified name of a `Gameplay` type, and there is no `link.xml`. Prefabs, data assets and Animator state behaviours reference the scripts by GUID, which did not change. `m_EditorClassIdentifier` lines still name `Assembly-CSharp`; most already named old namespaces, and the scripts load.
    - Gaps: no player build, no Play Mode run, no profiler capture. `Gameplay` alone also compiles without `UNITY_EDITOR` and the `UnityEditor` DLLs; this is an approximation of a player compile. Addressables content built before `daac0094` stores the old assembly name, so rebuild it before using it. The user check is in [[Work/User Acceptance Queue]].
  - **Approval (2026-12-26, user), for `Ui`, `Flow` and `Composition`:** "aprove all and just do all the stuff / don't wait for my approval all the time".
  - **Evidence for `Ui`, `Flow` and `Composition` (2026-12-26, commits `743c2682`..`bc10e6e2`):** the Editor compiles with 0 errors. 366/366 Edit Mode tests pass in batch mode: the selections of 58 and 308 (307 and one new test). The standalone scene loading harness passes 10/10. 435 types mapped and 0 exceptions, both unchanged. `ScopeRegistrations.txt` did not change. No existing asset changed.
    - Survey of the compiled references: the only code used from `Assembly-CSharp-firstpass` was `Image.DOFade`, in `FadeUi`. No module used a later module or loose code. TextMesh Pro comes from the `com.unity.ugui` package; `Assets/Plugins/TextMesh Pro` holds no scripts. `UnityEditor` code is only in `CustomButtonToggle`, inside `#if UNITY_EDITOR`.
    - `743c2682`: `FadeUi` calls `DOTween.ToAlpha` with `SetTarget(fadeImage)`, which is the body of `Image.DOFade`. Three calls in one file, so an asmdef for the DOTween modules was not worth it. New test: `FadeIn_TweensTheImageAlphaToOpaque`.
    - `423f58ad`: `SoulsLike.Ui.asmdef`. References: `MPUIKit`, `SoulsLike.Character.Runtime`, `SoulsLike.Core`, `SoulsLike.Gameplay`, `SoulsLike.Platform`, `UniTask`, `Unity.InputSystem`, `Unity.TextMeshPro`, `UnityEngine.UI`, `VContainer`. `AssetKeyTests` now looks for `CreateUi<T>()` calls in all production assemblies.
    - `243cf624`: `SoulsLike.Flow.asmdef`. References: `SoulsLike.Core`, `SoulsLike.Gameplay`, `SoulsLike.Platform`, `SoulsLike.Ui`, `UniTask`, `VContainer`.
    - `bc10e6e2`: `SoulsLike.Composition.asmdef`. References: `SoulsLike.Character.Runtime`, `SoulsLike.Core`, `SoulsLike.Flow`, `SoulsLike.Gameplay`, `SoulsLike.Platform`, `SoulsLike.Ui`, `VContainer`. The architecture tests still read `Assembly-CSharp`, so a project type outside the module folders fails as unmapped. `EnemyActorLifetimeTests` looks up the scope types in the new assembly.
    - `Assembly-CSharp` holds no type from `Assets/Scripts` any more, only third-party scripts.
    - Serialization: no asset holds a managed reference or an assembly-qualified name of a project type. The five `UnityEvent` listeners that name `Assembly-CSharp` belong to third-party demo types, which stay there. There is no `link.xml` and no VContainer source generator. `VContainerSettings` references `ProjectScope` by GUID. VContainer's `ParentReference` stores a type name without the assembly, so the split does not affect it.
    - Gaps: no player build and no Play Mode run. Each of the three assemblies also compiles without `UNITY_EDITOR` and the `UnityEditor` DLLs; this is an approximation of a player compile. Rebuild the Addressables content before a player build. The user checks are in [[Work/User Acceptance Queue]].
  - **Bug from W3 (found and fixed 2026-12-26, `ce00f82b`):** the scopes lost their parent, so the main menu and gameplay scopes could not resolve `IUiService`. Confirmed from the assets, the VContainer source and git history; not run in Play Mode.
    - Cause: `b560ca98` renamed the namespace `SoulsLike` to `SoulsLike.Composition`, but `parentReference.TypeName` stores the full type name as text. VContainer ignores a name it cannot find and uses the root `ProjectScope` instead.
    - `MainMenuScope.prefab` still named `SoulsLike.SharedSceneScope`, and `CoreScope.prefab` named `SoulsLike.MainMenuScope`.
    - In `DefaultLocation.unity`, `WorkShop.unity` and `ElevatorDemo.unity` the `CoreScope` value was `SoulsLike.SharedSceneScope`. The scene save in `e76deade` emptied it.
    - Fix: one `TypeName` line in each of the five assets, which restores the parents from before `b560ca98`. `CoreScope` in the three scenes and `MainMenuScope.prefab` name `SoulsLike.Composition.SharedSceneScope`; `CoreScope.prefab`, which no scene uses, names `SoulsLike.Composition.MainMenuScope`. Unity reserialized the five assets and changed nothing else.
    - Evidence: the new `ScopeParentReferenceTests` failed 6/6 before the fix and passes 6/6 after it. 372/372 Edit Mode tests pass in batch mode: the selections of 64 (58 and the 6 new cases) and 308. The standalone scene loading harness passes 10/10. In the Editor both prefab parents resolve to types in the `SoulsLike.Composition` assembly.
    - Gap: not run in Play Mode. The first user check in [[Work/User Acceptance Queue]] covers it.
  - **Plan state:** all waves are done and no known bug is open. The plan waits for the user checks.
  - **Guidance extracted:** [[Knowledge/Architecture/VContainer Lifecycle]] → Edge Cases (a renamed scope loses its children) and [[Knowledge/Architecture/Project Organization]] → Moving or Renaming Code.

## Risks and Rollback

- **Serialized references break on moves** if a file moves without its `.meta`. Mitigation: `Tools/Refactor` only; W0-b tests; scene and prefab spot checks per wave.
- **Addressables / UI keys resolved by class name** break on renames. Mitigation: W0-b; W3 runs those tests first.
- **Overlap with uncommitted branch work** (`fix/character-architecture` changes `Character.cs`, `EnemyActionExecutor.cs`, `CharacterScopeInstaller.cs`, scenes). Mitigation: Before-W0 step.
- **Exception list balloons** if the module map is wrong. Mitigation: open question 1; review the first-run counts before W1.
- Rollback: each commit is single-purpose; revert by commit. A wave that cannot pass its tests is reverted as a range.

## Validation

- Edit Mode only, through `Tools/Tests/Run-EditModeTests.ps1` with `-TestName` / `-Assembly`; never the full suite unless the user asks.
- Per wave: dependency test + the fixtures of every moved feature ([[Knowledge/Guides/Performance/Hot Path Protection]] → Guard Rails lists them for hot paths).
- Play Mode coverage is always a user gate in [[Work/User Acceptance Queue]].

## Execution Handoff

- Context keys: `code-rules`, `clean-architecture`, `vcontainer-lifecycle`, `hot-paths`, `test-guidelines`, `unity-cli`, `unity-testing`, `enemy-ai-change`, `animation-code` (animator-related moves), `ui-code` (UI moves).
- Files: all of `Assets/Scripts`; `Assets/Prefabs/View/VContainer/*.prefab` (scripts referenced by GUID, unaffected by moves done through Unity); `Assets/Settings/Data/AssetMappingData.asset`; root `AGENTS.md` (W9).
- Unity asset implications: moves change `.cs` paths only; GUIDs must stay. Any `.asset` / `.prefab` edit follows root `AGENTS.md` → Unity Asset Persistence.
- `ready` since 2026-12-15 (user approval). Execution still needs an explicit user request; start with the Before-W0 user steps.

### Decisions (2026-12-15, user approved all defaults)

1. Module map and R1–R7 accepted, with `Flow/` as its own module.
2. One namespace per Gameplay feature (`SoulsLike.Gameplay.<Feature>`).
3. Brace and member-order conventions apply only to files a wave touches; no formatting-only commit.
4. [[History/Superseded/Plans/Character Architecture and Readability Improvement]] and [[History/Superseded/Plans/Project Organization Remediation Plan]] closed as superseded on approval.
5. Character input path simplification approved (user, 2026-12-15): steps 1 and 4 in W5, step 2 in W7, step 3 in W8. Step 4 reverses [[History/Completed Plans/Character Clean Architecture]]'s "control seam" for future network control; `ICharacterActionExecutor` stays (the engine-free `SoulsLike.Character.Runtime` assembly needs it). Expected result: per-frame input path from seven steps to about four; `PlayerSessionInput`, `CharacterActorTick` and `IPlayerSession` removed; the gate checked once instead of three times.

### Original Open Questions (default in brackets)

1. Accept the target module map and R1–R7 above? [yes; `Flow/` as a separate module rather than folding orchestrators into `Composition`]
2. One namespace per Gameplay feature (`SoulsLike.Gameplay.Enemy`) versus per folder? [per feature]
3. Apply the brace and member-order conventions only to files a wave touches, or one formatting-only commit in W0? [only files touched]
4. Close [[History/Superseded/Plans/Character Architecture and Readability Improvement]] and [[History/Superseded/Plans/Project Organization Remediation Plan]] as superseded now, or in W9? [now, after this plan is approved]

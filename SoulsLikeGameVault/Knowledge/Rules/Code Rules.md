---
title: Code Rules
type: guide
domains:
  - architecture
  - code-style
status: current
authority: required
verified: 2026-12-15
updated: 2026-12-25
context_keys:
  - code-rules
aliases:
  - CODE_RULES
tags:
  - agent/context
  - vault/rules
---
# Code Rules

Project C# rules with reasons and examples. Root `AGENTS.md` owns the short form (Dependency Injection, Code Simplicity, Naming, C# File Organization) and wins on every conflict; this note adds detail it does not cover. Book background: [[Knowledge/Rules/Clean Architecture Rules]]. Runtime state: [[Knowledge/Rules/Runtime State Safety]].

Ported from the Empire at War `CODE_RULES` note on 2026-12-15; examples checked against live source on that date.

## Naming

- A name states the role in the game, not the pattern. Avoid `Manager`, `Helper`, `Handler`, `Command` unless the class really is one.
- `*Orchestrator` = a scene's entry point only: `CoreGameOrchestrator`, `GameOrchestrator`, `MainMenuOrchestrator`.
- `*System` = scene MonoBehaviour that owns many scene objects of one kind: `ElevatorSystem`, `LadderSystem`, `GraceSystem`, `GroundItemSystem`.
- `*Service` = plain C# class behind an interface, stateless or stateful, may tick: `LayerService`, `SaveService`, `SceneService`, `FadeService`.
  - Existing names that break these two roles: `CameraService`, `UiService`, `EnemyService` and `PreviewRenderService` are MonoBehaviours; `AmbienceSystem` is a plain class. Do not copy them; renaming needs the user.
- Screens are `XUi` + `XUiController` (`InventoryUi` / `InventoryUiController`); widgets inside a screen are `XView` (`AttributeRowView`). UI rules: [[Knowledge/Guides/UI/UI Code Build Guide]].
- A namespace segment must not equal a type name that code inside it uses: `Character`, `Camera` and `System` hid the type, so those namespaces are `Characters`, `Cameras` and `SystemMenu` ([[Knowledge/Architecture/Project Organization]] → Namespaces).
- Enemy classes keep the `Enemy` prefix; character classes keep `Character`.
- Fields and constants follow root `AGENTS.md` → Naming and the global rule: `_camelCase` private fields, unprefixed `camelCase` for `[SerializeField]`, `UPPER_SNAKE_CASE` for `const`.

## Strings and Loading

- **No magic strings.** Addressables keys, animator parameters and states, shader properties, mixer parameters, save keys: declared once, next to their owner. Animator and shader ids are `static readonly int` from `Animator.StringToHash` / `Shader.PropertyToID`.
  - Example: `CharacterAnimatorParameters` holds every Character animator hash.
  - Not in scope: on-screen display text; that is UI copy, not a key.
- **Load by type; no loose `GameObject` contracts.** Callers load and spawn the component type they need (`Object.Instantiate<T>(prefab, parent)`), and only the asset service touches raw `GameObject` loads.
  - Avoid: `new GameObject(...)` + `AddComponent` for a screen or widget; cloning a live object and stripping its scripts.
- A script-only MonoBehaviour with no serialized state needs no prefab: register it with VContainer's `RegisterComponentOnNewGameObject<T>(...)` instead of authoring one.

## Composition and Unity Entry Points

- **Composition roots register.** `LifetimeScope.Configure` and the `*Installer` classes (`CharacterScopeInstaller`, `EnemyScopeInstaller`) call `builder.Register…`. Creating runtime objects there is an exception to justify in a comment.
- **Unity message methods (`Awake`, `Start`, `OnEnable`, `OnDisable`, `OnDestroy`) do only Unity-object setup and teardown**: cache own references, subscribe or unsubscribe Unity callbacks, release native resources. No `async`, no asset loading, no startup flow, no game rules.
  - Why: Unity calls `Awake` in no fixed order across objects; VContainer entry points (`IInitializable`, `ITickable`, `IDisposable`) make plain C# classes own flow and logic.
  - A MonoBehaviour only Unity can create (a root scope, a scene object) starts its plain C# work from `Awake` in one line.
- **Events:** C# events or `System.Action`; never `UnityEvent` (root `AGENTS.md` → Code Simplicity). UniTask only for genuinely async work.
- **VContainer picks the constructor with the most parameters, private ones included.** Never add a longer private constructor to a container-built class; share wiring through a private method.

## Time

- Gameplay timers (cooldowns, recovery windows, reaction delays, memory forget times, leash checks) read one time source: `IGameplayClock.Now` (`Core/Timer`), implemented by `GameplayClock` (`Platform/Scenes`) and registered once in `ProjectScope`.
  - It starts at zero with the application, adds `Time.deltaTime` once per frame, and never goes back.
  - It stops only while `ISceneService.IsLoadingScene` is true. `GameState.Paused` does not stop it, because the world keeps running behind the menu (user decision, 2026-12-25).
  - It is never saved. Do not store its values in save data.
- Inject the clock through the constructor or the `[Inject]` method, or take a passed-in `now`. A scene object that VContainer does not build gets it from its owning system (`ElevatorSystem` → `ElevatorEndpoint`). Engine-free code (`SoulsLike.Character.Runtime`) takes `now`.
- **One timer, one source.** The stored timestamp and the value it is compared with both come from the clock. A `Time.time` on one side is a bug.
- `Timer` for gameplay: pass the clock, `TimerFactory.ConstructTimer(delay, () => _clock.Now)`. The overload without a clock uses `Time.time` and is for presentation only (footstep spacing).
- `Time.deltaTime` stays for per-frame motion, and `Time.time` stays for visuals, audio cue spacing and frame budgets.
- Tests use `FakeGameplayClock` (`Editor/Tests`) and set `Now`.

## Errors

- A `catch` names a specific exception type and states why it is safe to ignore, in a comment or a log line. No empty `catch`.
  - Known violations: `Ui/FpsCounter/OnGuiFpsCounter.cs` and `Editor/LayerConfigurationValidator.cs` have a bare `catch` that returns a fallback.
- Fail fast; no constructor null guards; no `?.` on mandatory dependencies (root `AGENTS.md` → Dependency Injection).

## Order

- Prefer contracts that need no order: an owner calls its parts explicitly, or data and events carry the dependency.
- When order is unavoidable, declare it in one place with a named constant. Never rely on registration order silently. Scope and lifecycle order: [[Knowledge/Architecture/VContainer Lifecycle]].

## Design

- **No speculative patterns.** A pattern, base hook, interface or null object needs a current caller.
- **Interfaces** sit at a feature boundary, or exist because 2+ implementations do. Inside a feature a concrete class is fine.
  - A test fake counts as an implementation only when the real class cannot run in an Edit Mode test (scene objects, files, wall-clock time): `FakeInputService`, `FakeSaveService`, `FakeSceneService`, `FakeAudioService`.
- **The consumer owns the interface**: it sits in the module that calls it and has only the members it needs; the provider implements it. Module direction: [[Knowledge/Architecture/Project Organization]] → Module Rules.
- **Same actor → same feature folder; classes stay separate.** A screen's view, controller and model, or an entity's components, answer to one actor but are not merged. Never merge look-alikes that serve different actors; name the actor before proposing a merge.
  - Compare failure paths before merging copies. If one copy throws and the other returns quietly, the merge is a behaviour change, not a cleanup.
- **Split a class only where a part owns its own state and changes for its own reason.** `EnemyController` gave its combat, search and patrol goals away; `MovementComponent` and `CameraService` stayed whole, because their parts write the same state.
- **A state owns its rules.** Entry and exit rules, gates and the facts other code reads live with the state. Other code never compares the state enum. Enemy specifics: [[Knowledge/Rules/Enemy AI Change Rules]].
- **Plain data crosses save and scene boundaries.** Save data and scene-to-scene setup carry primitives, enums, ids and Unity value types, never components or models.
- **Growing content lives in data.** Closed sets stay enums. Lists that grow with content (enemies, weapons, items, moves) are ScriptableObject definitions: `EnemyBehaviourProfile`, `WeaponMovesetDefinition`, `EnemyCatalog`.

## Conventions

- One top-level type per file, named after the type (root `AGENTS.md` → C# File Organization). Exception: a generic and non-generic type with the same name may share the file named after the non-generic type.
- Static methods: `private static` pure helpers are fine. `public static` only for named constructors (`Create`, `From`, `Parse`) and `internal` test hooks. The same helper body in 2+ classes → one shared static helper.
- Enums: one mapping per enum (its data catalog if one exists, else one `XLabels` / `XAssets` class). Parallel enums use one explicit map, never offset arithmetic.
- Member order: consts → static readonly → `[SerializeField]` (Header groups kept) → injected readonly → mutable state → events → properties → constructor / `Construct` → lifecycle → public → private. A private helper may sit below its first caller. Apply to files you touch.
- Braces on every body, one-line `if`/`else`/loops included. Apply to files you touch.

## Tests

- Tests use the public API. Reflection into private state only for state-corruption safety tests ([[Knowledge/Rules/Runtime State Safety]]).
  - Why: reflection tests break on private renames and splits with behaviour unchanged, and can set states the code never reaches.
- Test execution and safety: root `AGENTS.md` → Test Execution and [[Knowledge/Guides/Testing/Unity Test Framework Test Flow]].

## Edge Cases

- A root `LifetimeScope` may need one fire-and-forget async step before any container exists: keep it a private method with a stated reason, never `async void Awake` itself.
- The new scene's objects already tick while the loading scene unloads. The gameplay clock still stands still in those frames, but `Time.deltaTime` motion and recovery run.

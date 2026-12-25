---
title: Vault Restructure and Engineering Guidance Migration
type: plan
domains:
  - documentation
  - architecture
  - tooling
status: done
completed: 2026-12-15
authority: advisory
updated: 2026-12-15
aliases:
  - Empire at War Guidance Migration
tags:
  - work/plan
---

# Vault Restructure and Engineering Guidance Migration

## Plan Contract

### Goal

Give this vault the engineering guidance that `F:\Private\empire-at-war\EmpireAtWarDocumentation\` already has (code rules, clean architecture, tests, runtime safety, VContainer lifecycle, performance, tooling) and the few structural pieces this vault lacks (rules area, user-acceptance stage, note flags), without replacing this vault's own lifecycle. Every new required note becomes policy only through [[Meta/Agent Context Registry]].

### Source Research and Decisions

- Source: `F:\Private\empire-at-war\SoulsLike_Migration_Prompt.md`, source `AGENTS.md`, and a read-only survey of the source vault (2026-12-15).
- **Keep this vault's lifecycle** (`Research → Work → History`, registry-driven authority, Title Case filenames, frontmatter in [[Meta/Vault Guide]]). It is stricter than the source's `TODOs → Review → Done` and already wired into `AGENTS.md`, skills and catalogs. Port only the source's missing *stage* (user acceptance), not its folders.
- Source notes are translated, not copied: RTS, Mirror, Burst-heavy battle and ship content is dropped; Battle/Ships map to combat/character/enemy.
- Rename every ported note to Title Case (`CODE_RULES.md` → `Code Rules.md`) and keep the old name in `aliases`.
- Already done in this session (not part of this plan): root `CLAUDE.md` wrapper importing `AGENTS.md`, `.mcp.json` mirror of `.codex/config.toml` (obsidian tombstone not mirrored), `com.unity.pipeline` 0.7.0-exp.1 → 1.1.0 (Editor ready on port 7801, 0 console errors).

### Assumptions and Non-Goals

- Read-only on the source project.
- No Obsidian configuration, credentials, ports, plugins or MCP auth changes (`AGENTS.md` → Obsidian Configuration Protection).
- Not in scope: the code refactor waves (feature-first tree, Cecil dependency test). This plan only writes their guidance and a separate draft plan for them (Phase 7).
- Skipped source material: ALO/Blender import, RTS asset guides, `BATTLE_PERFORMANCE_GUIDELINES`, `EMPIRE_AT_WAR_OPTIMIZATION_COOKBOOK`, `SELECTION_SYSTEM`, `WEAPON_EFFECTIVE_DPS_LIMITATIONS`, map generation, multiplayer, tactical markers, game-design tools.

### Success Criteria

- Every ported note exists under the target folders below, with valid frontmatter, Title Case name and alias of the source name.
- Every `required` note has a registry row whose registered headings exist verbatim.
- `Home.md`, `Architecture Index`, `Vault Guide` link the new areas; no broken wikilinks in changed notes.
- `AGENTS.md` keeps its project-specific sections and gains only routing lines to the new notes plus the Pipeline 1.1 command fixes.

## Target Vault Structure

Changes marked **new**; everything else stays.

```text
SoulsLikeGameVault/
├── Home.md                         updated: links Rules, Performance, Tooling, acceptance queue
├── Meta/                           Vault Guide gains Note Flags + Acceptance stage
│   └── Agent Context Registry.md   new rows (see Phase 6)
├── Knowledge/
│   ├── Rules/                      **new** — engineering policy (required via registry)
│   ├── Architecture/               + Module Map, VContainer Lifecycle, Popup System
│   ├── Game Design/                unchanged
│   └── Guides/
│       ├── Performance/            **new**
│       ├── Tooling/                + Graphify, Diagrams, MCP Setup, Unity Pipeline CLI
│       ├── Testing/ UI/ Animation/ unchanged (Testing gets the Pipeline 1.1 fix)
├── Work/
│   ├── Plans/ Issues/              unchanged
│   ├── Review/                     **new** — code-complete, waiting for user acceptance
│   └── User Acceptance Queue.md    **new**
├── Research/                       unchanged
└── History/                        + Superseded/Root Docs (stray repo-root notes)
```

## Guidance Map

| Source note | Target note | Verdict | Authority |
|---|---|---|---|
| `Rules/CODE_RULES.md` | `Knowledge/Rules/Code Rules.md` | adapt: drop Mirror/Replica, RTS enums; `BattleClock` → game clock; Souls-like examples; reconcile with `AGENTS.md` Naming/Code Simplicity (AGENTS wins) | required |
| `Rules/CLEAN_ARCHITECTURE_RULES.md` | `Knowledge/Rules/Clean Architecture Rules.md` | adopt as-is (book summary) | advisory |
| `Rules/CLEAN_ARCHITECTURE_AGENT_CHECKLIST.md` | `Knowledge/Rules/Clean Architecture Checklist.md` | adopt, new banner | required |
| `Rules/TEST_GUIDELINES.md` | `Knowledge/Guides/Testing/Test Guidelines.md` | adapt: stamina/poise/damage/i-frame patterns; merge pointer with existing UTF flow note | required |
| `Rules/RUNTIME_STATE_SAFETY.md` | `Knowledge/Rules/Runtime State Safety.md` | adapt: keep rules, drop incident; lock-on, combo, defense meters | required |
| `Rules/ENEMY_AI_CHANGE_RULES.md` | `Knowledge/Rules/Enemy AI Change Rules.md` | adapt: data first, one owner per number, state class per behaviour, hold timers, one behaviour per commit; drop economy | required |
| `Rules/UNITY_JOBS_AND_THREADING_RULES.md` | `Knowledge/Guides/Performance/Jobs and Threading Rules.md` | adapt, trimmed: execution-model choice, async ownership; minimal Burst | advisory |
| `Rules/UNITY_OPTIMIZATION_COOKBOOK.md` | `Knowledge/Guides/Performance/Optimization Cookbook.md` | adopt; URP wording → HDRP | advisory |
| Clean Architecture Review `Q7_CPU_Hot_Path_Protection.md` | `Knowledge/Guides/Performance/Hot Path Protection.md` | adapt: method only, applied to animation, hitbox, AI tick, character update | required |
| `Rules/UI_CODE_BUILD_GUIDE.md` | existing `Knowledge/Guides/UI/UI Code Build Guide.md` | diff only: source was derived *from* ours; pull back improvements, drop its stale type-first line | (existing) |
| `Rules/UI_UX_GUIDELINES.md` | existing `Unity UI Asset Layout and Troubleshooting Rules` | take §6 Image binding safety + §7 checklist only | (existing) |
| `Architecture/UI_REFACTORING_PLAYBOOK.md` (+ Research) | `Knowledge/Architecture/UI/UI Refactoring Playbook.md` | adapt: MVP order, symmetric subscribe/dispose, templates | advisory |
| `Architecture/VCONTAINER_LIFECYCLE.md` | `Knowledge/Architecture/VContainer Lifecycle.md` | adapt: scopes/installers of this project; ordered lifecycle rules; mark coordinator as "to port" | required |
| `Architecture/POPUP_SYSTEM.md` | `Knowledge/Architecture/UI/Popup System.md` | adapt pattern only if a popup stack is planned (open question 4) | advisory |
| `Architecture/PROJECT_ORGANIZATION.md` | existing `Knowledge/Architecture/Project Organization.md` | adapt: type-first assets + feature-first scripts; "where a new file goes" | required after Phase 7 |
| `Architecture/00_Architecture.md` | existing `Architecture Index` | structure only | — |
| `Architecture/Ship_Ability_Readiness_...` | `Research/Ability Readiness Pattern.md` | idea only, for skills/spells | evidence |
| `Rules/DOCUMENTATION_ORGANIZATION.md`, `NOTE_FLAGS.md` | `Meta/Vault Guide.md` sections `Note Flags`, `Guidance Extraction`, `Acceptance Stage` | adapt into existing guide | required |
| `Rules/AGENTS.md` | `Knowledge/Rules/Rules Index.md` | rebuild as index of `AGENTS.md` section → vault note | index |
| `TODOs/User_Acceptance_Queue.md` | `Work/User Acceptance Queue.md` | structure only | required (`work-routing`) |
| `Project_Overview.md` | `Knowledge/Architecture/Project Overview.md` | template: Unity 6000.4.7f1, HDRP 17.4, VContainer 1.19, Pipeline 1.1.0 | advisory |
| `Tooling/00_Tooling.md` | `Knowledge/Guides/Tooling/Tooling Index.md` | adapt | index |
| `Tooling/GRAPHIFY_GUIDE.md` | `Knowledge/Guides/Tooling/Graphify Guide.md` | adopt; graphifyy 0.9.54, `graphify-out/` | advisory |
| `Tooling/Diagrams.md` | `Knowledge/Guides/Tooling/Diagrams.md` | adopt only if PlantUML tool is ported (open question 3); else merge rules into Vault Guide Diagram Rules | advisory |
| — (new) | `Knowledge/Guides/Tooling/MCP Setup.md` | server table: unity, serena `:9121`, soulslike-vault, graphify, blender; which client file mirrors which | advisory |
| — (new) | `Knowledge/Guides/Tooling/Unity Pipeline CLI.md` | Pipeline 1.1 grouped commands and kebab-case params; replaces flat names | required |
| `AssetPipeline/Guides/ADDRESSABLES_BUNDLE_GUIDE.md` | `Knowledge/Guides/Addressables Bundle Guide.md` | adapt Rules / Decision / Edge Cases only | advisory |
| `Tooling/Battle_Attribution_Instruments.md`, `Crash_Reporting.md` | Performance / Tooling notes | adapt lightly, later | advisory |

## Execution Plan

- [x] Phase 1 — Structure: create `Knowledge/Rules/`, `Knowledge/Guides/Performance/`, `Work/Review/`, `Work/User Acceptance Queue.md`; add `Note Flags`, `Guidance Extraction`, `Acceptance Stage` sections to [[Meta/Vault Guide]]; add `review` to the status list and `flag/*` tags. Verify: Work Queue base still renders draft/executable lists; no `.obsidian` file changed (`git status -- SoulsLikeGameVault/.obsidian`).
  - Done 2026-12-15: `Acceptance Stage`, `Guidance Extraction`, `Note Flags` added to [[Meta/Vault Guide]] with `review` status and `acceptance` / `completed` / `review_after` properties; [[Work/User Acceptance Queue]] created; `Work/Review/` created (empty, so git does not track it until the first note moves in); `Awaiting Acceptance` view added to `Work/Work Queue.base` and [[Work/Work Queue]]; registry rows `vault-usage`, `work-routing` extended and `acceptance-queue` added. `Knowledge/Rules/` and `Knowledge/Guides/Performance/` are created with their first notes in Phases 2 and 4.
  - Not verified: rendering of the new Bases view in Obsidian (Obsidian was not opened).
- [x] Phase 2 — Rules: port the five `Knowledge/Rules/` notes + `Rules Index`. Verify: each has frontmatter, alias, no RTS terms (`grep -i "ship\|fleet\|mirror\|squadron"` empty).
  - Done 2026-12-15: [[Knowledge/Rules/Code Rules]], [[Knowledge/Rules/Clean Architecture Rules]] (verbatim body), [[Knowledge/Rules/Clean Architecture Checklist]] (with a project layer table), [[Knowledge/Rules/Runtime State Safety]], [[Knowledge/Rules/Enemy AI Change Rules]], [[Knowledge/Rules/Rules Index]]. Class names checked against live source.
  - Findings recorded as `flag/revisit`: gameplay timers read `Time.time` in 24 sites with no game clock; enemy goals are an `EnemyGoal` switch in `EnemyController`, not one class per goal. Known violation noted: bare `catch { }` in `Editor/LocationBakeTool.cs`.
  - Required notes are not routable until their registry rows land in Phase 6.
- [x] Phase 3 — Architecture: `VContainer Lifecycle`, `Project Overview`, `UI Refactoring Playbook`, `Project Organization` rewrite (status stays `needs-review` until Phase 7 lands), optional `Popup System`. Verify: every class/path cited exists (Serena `find_symbol` / file check); unverified claims flagged.
  - Done 2026-12-15: [[Knowledge/Architecture/VContainer Lifecycle]] (scope hierarchy from source and serialized scope prefabs; VContainer child-scope disposal confirmed in VContainer 1.19.0 docs), [[Knowledge/Architecture/Project Overview]], [[Knowledge/Architecture/UI/UI Refactoring Playbook]], [[Knowledge/Architecture/Project Organization]] (rewritten from live folders, stays `needs-review`). Popup System skipped (open question 4 default).
  - Findings recorded as `flag/issue`: `UiFactory.CreateUi` leaks a child scope per call; `CharacterFactory` / `EnemyFactory` leave the scope alive if creation throws; `UiFactory` loads `"AssetMappingData"` by literal key; `CoreScope.prefab` default parent is `MainMenuScope` (overridden in `DefaultLocation.unity`); `MainMenuUiController`, `SystemUiController`, `TravelUiController` lack `IDisposable`; `BaseUi.cs` and `UiService.cs` each hold two types.
  - Old Project Organization errors fixed: listed Mirror in `Plugins/` and claimed no root `Assets/Editor/`.
- [x] Phase 4 — Performance and testing: `Optimization Cookbook`, `Jobs and Threading Rules`, `Hot Path Protection` (inventory of this project's per-frame units), `Test Guidelines`. Verify: hot-path inventory matches live `Update`/`Tick` owners.
  - Done 2026-12-15: [[Knowledge/Guides/Performance/Optimization Cookbook]] (HDRP), [[Knowledge/Guides/Performance/Jobs and Threading Rules]] (trimmed; no jobs exist yet), [[Knowledge/Guides/Performance/Hot Path Protection]] (15 live per-frame units H1–H15 with guard rails and fixtures), [[Knowledge/Guides/Testing/Test Guidelines]] (Souls-like patterns). Classes, fields and fixtures checked against live source.
  - Findings: no jobs, Burst, pools, profiler markers or performance baseline exist; `Physics.SyncTransforms()` in `ElevatorView`; per-tick `TryGetComponent` in enemy and hit paths (cost not measured). Recorded as `flag/issue`: `EnemyCatalogTests` asserts an exact shipped catalog count; 18 test files use reflection into private state.
- [x] Phase 5 — Tooling: `Tooling Index`, `Graphify Guide`, `MCP Setup`, `Unity Pipeline CLI`, `Diagrams` (if approved). Fix stale Pipeline command names in `Unity Test Framework Test Flow`, `AGENTS.md` (`list_open_scenes`, `assert_test_ready`, `run_tests`, `test_status`, `--async_tests`) and `.agents/skills/soulslike-validation`. Verify: each documented command runs against the live Editor (`unity command <group>` lists it).
  - Done 2026-12-15: [[Knowledge/Guides/Tooling/Unity Pipeline CLI]] (old→new command table, project `assert_test_ready`), [[Knowledge/Guides/Tooling/MCP Setup]], [[Knowledge/Guides/Tooling/Graphify Guide]], [[Knowledge/Guides/Tooling/Tooling Index]]. Stale Pipeline names replaced in root `AGENTS.md` (Test Execution, Unity Test Safety, Unity Asset Persistence, Unity CLI Argument Rules), [[Knowledge/Guides/Testing/Unity Test Framework Test Flow]], `.agents/skills/soulslike-validation/SKILL.md`, `.agents/skills/soulslike-probuilder/references/{setup,validation}.md`, and the `unity-testing` registry signals. Diagrams skipped (open question 3 default).
  - Ported `Tools/Tests/Run-EditModeTests.ps1` (requires `-TestName` or `-Assembly`; no full-suite or Play Mode pass; restores auto-tick). Verified: `CombatDefenseModelTests` 10/10 passed, exit 0; no-filter call exit 2.
  - Changed default for open question 5: `setup-mcp.*` not ported. It depends on Empire at War's `Tools/McpVault` and `Tools/Penpot` and mainly installs Node, uv and the Unity CLI, which are already installed here.
  - Verified live: every documented command resolves in Pipeline 1.1.0; old flat names fail; `--async_tests` exits 2; the async runner ignores `--timeout` (package source).
  - Resolved 2026-12-15 (user approved): Graphify MCP pin raised 0.9.54 → 0.9.125 in `.codex/config.toml`, `.codex/agents/graph-explorer.toml`, `.mcp.json`; stdio query verified.
  - Findings (`flag/issue`): obsidian bearer token tracked in `.codex/config.toml`; console buffer holds an `AssetImportWorker5 has crashed` error from the upgrade time.
- [x] Phase 6 — Wiring: registry rows for new required/advisory notes (keys: `code-rules`, `clean-architecture`, `runtime-state`, `enemy-ai-change`, `vcontainer-lifecycle`, `hot-paths`, `test-guidelines`, `unity-cli`, `mcp-setup`, `acceptance-queue`); update `Home.md`, `Architecture Index`, `Vault Status Index`; add `AGENTS.md` routing lines (no rule duplication). Move stray root notes (`SoulsLikeGameVault_Consolidated.md`, `ANTIGRAVITY_OBSIDIAN_NO_MANUAL_START_PLAN.md`, `GRAPHIFY_VALIDATION_REPORT.md`, `LOCAL_SUBAGENTS_SETUP.md`, `Documentation/Ladders.md`) into `History/Superseded/Root Docs/` or `Research/`. Verify: every registered heading exists verbatim; link check on changed notes.
  - Done 2026-12-15: 12 registry rows added (`code-rules`, `clean-architecture`, `runtime-state`, `enemy-ai-change`, `vcontainer-lifecycle`, `hot-paths`, `test-guidelines`, `unity-cli`, `optimization`, `jobs-threading`, `mcp-setup`, `graphify`; `acceptance-queue` came in Phase 1). Check: 38 rows, every registered heading exists verbatim, no duplicate keys.
  - [[Home]], [[Knowledge/Architecture/Architecture Index]] (also lists the previously missing Elevator, Enemy and Scene Loading notes) and [[Meta/Vault Status Index]] (flag search) updated. Root `AGENTS.md` gained an `Engineering Guidance Routing` table (keys only, no rule text), an acceptance-stage line and the test-runner pointer.
  - Moved with `git mv` (renames staged): `SoulsLikeGameVault_Consolidated.md`, `ANTIGRAVITY_OBSIDIAN_NO_MANUAL_START_PLAN.md`, `GRAPHIFY_VALIDATION_REPORT.md` → `History/Superseded/Root Docs/`; untracked `LOCAL_SUBAGENTS_SETUP.md` moved there too; `Documentation/Ladders.md` → [[Knowledge/Architecture/Systems/Ladder System]] (`needs-review`). Each gained frontmatter. No credential values found in them (only commit hashes).
  - Left in place (not in scope): `docs/ui-ai/PENPOT_FLOW_PROJECT_AUDIT.md`. No `.obsidian` file changed by this work.
- [x] Phase 7 — Hand-off: write a separate draft plan `Clean Architecture Refactor Waves.md` (W0 Cecil dependency test + module map + shrinking exception list → W1 dead code → W2 Core → W3 renames → W4 feature folders → W5 contracts → W6 splits → W7 dedupe → W8 behaviour changes → W9 docs → W10 modules), reconciled with the in-progress `Character Clean Architecture`, `Character/Enemy Factory DI Refactor` plans and the draft `Project Organization Remediation Plan`. Verify: no overlap with in-progress plans left unresolved.
  - Done 2026-12-15: [[Work/Review/Clean Architecture Refactor Waves]] (draft) with a target module map, rules R1–R7, waves W0–W10 and a reconciliation table for the seven overlapping plans. Two factory DI plans and Option A's review are prerequisites; Readability is superseded; Option B is an optional W10 input; Project Organization Remediation is superseded for scripts; Lifecycle Remediation becomes W8.

## Outcome

All seven phases done on 2026-12-15. Nothing was committed; the user commits.

Guidance extraction: every reusable rule from this plan now lives in canonical notes — [[Knowledge/Rules/Rules Index]], [[Knowledge/Guides/Tooling/Tooling Index]], [[Knowledge/Guides/Performance/Hot Path Protection]], [[Knowledge/Architecture/VContainer Lifecycle]] and [[Meta/Vault Guide]] (Acceptance Stage, Guidance Extraction, Note Flags). Record: [[History/Records/2026-12-15 Vault Restructure and Engineering Guidance Migration]].

## Risks and Rollback

- Conflicting authority: ported rules may contradict `AGENTS.md` (e.g. source allows guard patterns this project forbids). `AGENTS.md` wins; record each conflict in the ported note.
- Registry bloat: too many `required` rows slow agent routing. Only rules that constrain code are `required`.
- Stale claims: ported architecture text names RTS types. Phase verifications grep for them.
- Rollback: all changes are Markdown in git; revert per phase commit.

## Validation

- Markdown-only plan: no Unity tests. Phase 5 is checked by running each documented CLI command against the live Editor.
- Link and heading checks via `soulslike-vault` MCP or grep over the vault.

## Execution Handoff

- Required context keys: `vault-usage`, `plan-workflow`, `work-routing`; `unity-testing` for Phase 5.
- Files: `Meta/Vault Guide.md`, `Meta/Agent Context Registry.md`, `Home.md`, `Knowledge/Architecture/Architecture Index.md`, `Knowledge/Architecture/Project Organization.md`, `Knowledge/Guides/Testing/Unity Test Framework Test Flow.md`, `Work/Work Queue.md`, root `AGENTS.md`, `.agents/skills/soulslike-validation/SKILL.md`.
- No Unity asset implications.

### Open Questions (default in brackets)

1. Add a `Work/Review/` stage + `User Acceptance Queue`, or keep `in-progress` until the user accepts? [add it]
2. Port the 4-category split (Features/Bugs/Refactoring/Optimization) into `Work/Plans/`? [no — use a `domains` property, folders stay flat]
3. Port the PlantUML diagram tool (`Editor/Diagrams` + `Tools/PlantUml`)? [no — keep Mermaid per Vault Guide]
4. Port the Popup System pattern now? [no — only when a popup stack is planned]
5. Port Empire at War's `Tools/` scripts (`McpVault` service, `Graphify` watcher, `setup-mcp.*`, `Refactor/`, `Tests/Run-EditModeTests.ps1`)? [port `Run-EditModeTests.ps1` and `setup-mcp.*` in Phase 5; `Refactor/` with Phase 7]
6. Rotate/remove the obsidian bearer token committed in `.codex/config.toml`? [report only; needs an explicit Obsidian-config request]

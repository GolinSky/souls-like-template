---
title: Runtime State Safety
type: guide
domains:
  - architecture
  - combat
  - testing
status: current
authority: required
updated: 2026-12-15
context_keys:
  - runtime-state
aliases:
  - RUNTIME_STATE_SAFETY
tags:
  - agent/context
  - vault/rules
---
# Runtime State Safety

## Goal

- One wrong field must not stop a whole gameplay system for the rest of the session.
- Tests must cover every way a target or reference is cleared, not only the way the feature sets it.

Ported from the Empire at War vault on 2026-12-15. The source incident: a flag stored next to a target reference was reset at 4 of 5 clear sites; a per-frame batch then replayed the bad entry every frame and froze all weapon retargeting for the rest of a match. The examples below are Souls-like translations of that pattern, not known defects in this project.

## Rules

- **Paired state has one writer.** A flag or index that describes a reference (for example a lock-on target and its "is locked" flag, a critical victim and its execution phase, a queued action and its buffer window) is written only by one method that sets both. Never assign either field directly elsewhere.
- Prefer deriving the flag from the reference (store the mode with the target) over a separate bool.
- Adding a field next to an existing reference → find every `_ref = null` / `_ref = x` site and update each one in the same change.
- **Per-frame batches must not replay a failed entry.** When producers re-queue every frame (target candidates, perception stimuli, hit requests), clear the request list in `finally`. The exception still propagates (fail fast); only the replay stops.
- Do not clear in `finally` when entries are one-shot events (entity spawned or despawned, item picked up): dropping them loses state silently. Fix the cause instead and note the risk.
- No `try/catch` that swallows; no null guard at the reader to hide broken state (root `AGENTS.md` → Dependency Injection).

## Tests

- For every new field paired with a target, test each clear path: reset, target removed, target despawned or dead, owner released to a pool, scene unload.
- Death and despawn tests cover every mode the code distinguishes (for example soft lock versus hard lock, riposte versus backstab), not only the default.
- Batch processors: one test where an entry throws → assert the queue is empty after processing.
- Corrupt state on purpose through reflection to prove a batch guard; do not rely on the original bug still existing. This is the one allowed use of reflection in tests ([[Knowledge/Rules/Code Rules]] → Tests).

## Why Unit Tests Miss This

- Edit Mode tests drive one component; few tests run a state machine, its target and a target death together.
- Real fights run only in Play Mode, which agents do not run (root `AGENTS.md` → Test Execution).
- Nobody reads `Player.log` after a playtest unless it is part of the routine.

## Playtest Log Check

After a playtest, grep the log for exceptions before the next launch overwrites it:

```sh
grep -A1 -E "^[A-Za-z.]*Exception:" Player.log | grep -E "Exception|^  at " | sort | uniq -c | sort -rn | head
```

- Player path: `%USERPROFILE%\AppData\LocalLow\DefaultCompany\SoulsLikeTemplate\Player.log` (previous run: `Player-prev.log`). The folder follows `companyName` / `productName` in Player Settings.
- Editor play sessions log to `%LOCALAPPDATA%\Unity\Editor\Editor.log`.

## Scan Method

To audit a class for these defects:

- Flag-guarded reads (`_flag && _ref.` or `_flag ? _ref.`) where a method that sets `_ref = null` never writes the flag.
- Loops in `Tick` / `LateTick` / `FixedTick` classes that clear a member list only after the loop.

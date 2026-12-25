---
title: Jobs and Threading Rules
type: guide
domains:
  - performance
  - architecture
status: current
authority: advisory
verified: 2026-12-15
updated: 2026-12-15
context_keys:
  - jobs-threading
aliases:
  - UNITY_JOBS_AND_THREADING_RULES
tags:
  - vault/rules
---
# Jobs and Threading Rules

Read before adding a C# job, Burst code, a worker thread or shared state touched from async code. Ported and trimmed from the Empire at War vault on 2026-12-15.

> Prefer clear ownership, independent data and explicit dependencies. Jobs are a tool, not a goal: the target is a simpler, correct, measurable implementation.

## Current Baseline

- No production code uses the job system, Burst, native containers, threads or locks today (checked 2026-12-15). Async work uses UniTask on the main thread.
- Installed as package dependencies, not used directly: Burst `1.8.29`, Collections `6.4.0`, Mathematics `1.3.3`. Check the package docs before relying on a version-specific API.
- A first job therefore needs a measured reason ([[Knowledge/Guides/Performance/Optimization Cookbook]]) and its own plan.

## Choose the Execution Model First

| Work | Start with |
|---|---|
| Gameplay decisions, anything touching GameObjects, Transforms, Animator or UI | Main thread |
| Waiting (frames, I/O, Addressables, scene loads) | UniTask / Awaitable — async is not parallel |
| Repeated numeric work over many items (many enemies' perception math, crowd steering) | Burst job over plain data, after measuring |
| Physics queries for many agents | `RaycastCommand` / `SpherecastCommand` batches, after measuring |
| Shared mutable managed state | One owner and message passing; a small `lock` only if truly shared |

- `async` / `await` / UniTask do not move work off the main thread by themselves.
- Unity object APIs are main-thread only unless the API says otherwise. A lock does not make an engine call legal off-thread.

## Ownership and Data Flow

```text
Main thread: gather a snapshot (+ stable ids)
  -> job: compute on copied, Burst-compatible data only
  -> completion boundary: JobHandle.Complete()
  -> main thread: validate ids, then apply
```

- One feature-level owner (a scoped service) owns buffers, scheduling, completion, result publication and disposal. No global job manager.
- Jobs never receive components, ScriptableObjects, models or the DI container. Copy values into blittable structs first.
- Copying a `NativeArray` struct aliases the same memory; a snapshot must be independent.
- Results carry a request id; discard results whose owner despawned or re-requested meanwhile.

## Job Rules

| ID | Rule |
|---|---|
| JOB-01 | Inputs are job fields; outputs go to explicit native storage. No managed types, delegates, LINQ or mutable statics in Burst code, including helpers called from `Execute`. |
| JOB-02 | Mark genuine inputs `[ReadOnly]`; `[WriteOnly]` only if the job never reads the container. |
| JOB-03 | Pass producer handles to consumers; combine only where a consumer needs both. |
| JOB-04 | `Complete()` the covering handle before the main thread reads outputs or reuses, resizes or disposes buffers. `IsCompleted` is not the handoff. |
| JOB-05 | `Schedule` + immediate `Complete` is valid. Completing in a later frame is a gameplay-latency decision and must be stated. |
| JOB-06 | `IJobParallelFor` iterations must be independent (iteration `i` writes output `i`); order is not guaranteed. |
| JOB-07 | `NativeDisableParallelForRestriction`, `NativeDisableContainerSafetyRestriction` and unsafe pointers are forbidden without a written invariant and a test. Never add them to silence a safety error. |
| JOB-08 | Allocators: `Temp` stays scope-local; `TempJob` is freed within 4 frames; `Persistent` for owner-lifetime buffers. One disposer per allocation. |
| JOB-09 | Scheduled jobs cannot be cancelled. Shutdown: stop requests → stop scheduling → `Complete()` → drop stale results → `Dispose` buffers, wired into the owner's `IDisposable` ([[Knowledge/Architecture/VContainer Lifecycle]]). |
| JOB-10 | Race-free is not deterministic. Define tie-breaking explicitly when order matters. |
| JOB-11 | Check numeric inputs (`math.isfinite`) where bad data is possible; fall back to a serial path rather than spreading NaN. |
| JOB-12 | No `throw` in Burst code for runtime failures (Player builds abort). Write a failure code to native storage; the managed caller logs and falls back. |

## Managed Threading

- `lock` a private dedicated object; no `await`, Unity calls, event invocation or job completion under a lock.
- `Interlocked` protects one operation; `volatile` gives visibility only.
- No `Task.Wait()`, `.Result`, `Thread.Join` or busy-waiting on the main thread.

## Performance Claims

- Measure the whole path: gather → schedule → execute → complete → apply → cleanup, with `ProfilerMarker`s around schedule and complete.
- Never call code "faster", "thread-safe" or "deterministic" because it compiles, has `[BurstCompile]`, or showed no safety error in one run. Say what was measured and what remains unverified.

## Project Adaptations

- No constructor `ArgumentNullException` guards (root `AGENTS.md` → Dependency Injection).
- Job structs are `internal`, one type per file, `const` fields in `UPPER_SNAKE_CASE`.
- A job type in an `.asmdef` needs Burst, Collections and Mathematics references.

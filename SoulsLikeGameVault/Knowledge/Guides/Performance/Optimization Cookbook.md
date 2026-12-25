---
title: Optimization Cookbook
type: guide
domains:
  - performance
  - rendering
  - assets
status: current
authority: advisory
updated: 2026-12-25
context_keys:
  - optimization
aliases:
  - UNITY_OPTIMIZATION_COOKBOOK
tags:
  - vault/rules
---
# Optimization Cookbook

Generic method for any optimization task: download size, memory, frame time or VFX cost. CPU code that runs every frame also follows [[Knowledge/Guides/Performance/Hot Path Protection]]. Threading: [[Knowledge/Guides/Performance/Jobs and Threading Rules]].

Ported from the Empire at War vault on 2026-12-15; RTS-only recipes removed. The project moved from HDRP to URP on 2026-12-25 ([[Work/Review/HDRP to URP Migration]]). Project-specific evidence predates the move and was measured under HDRP: [[History/Superseded/Plans/HDRP Optimization Verification and Execution]], [[Work/Plans/DefaultLocation Memory Optimization]].

## Rules

- Write down the symptom, the unit, the scenario and what would count as success. Frame time, download bytes, installed bytes, resident memory and first-use latency each get their own acceptance criteria.
- Keep the player-visible contract before changing cost. Record reference views, combat timing, input latency and effect lifetimes. Keep an importer rollback record and restore candidates that fail a gate.
- Record the capture context: revision, content catalog, platform and graphics API, build type, hardware, quality level and its URP asset, resolution and dynamic resolution / upscaler, anti-aliasing, frame cap and VSync. Record the scene route, camera pose, active enemies and effects, and cold or warm state.
- Agents do not profile in Play Mode. Captures come from the user, preferably a Development Player; queue the capture as an acceptance gate ([[Work/User Acceptance Queue]]).

## Implementation

### Reduce a Download or Install

1. Build the same target and content revision before and after. Keep the catalog, build layout report, bundle sizes and Player build report. Separate built-in scenes and Resources from Addressables.
2. Follow a real entry point (opening the menu, loading a zone, spawning an enemy). List its explicit entries, transitive dependencies and bundle closure. Check duplicated objects separately from shared paths.
3. Group assets by when they load and release together. Move shared dependencies only when the layout shows a gain. For optional entries, load on demand and verify the caller releases its handle.
4. For identical source files, compare importer settings, alpha, color space, wrap, GUID consumers and aliases before merging. Rebuild, then compare cold first use, hot reuse and memory after exit.
5. When bytes sit in textures, inspect the resolved platform format, dimensions, mip chain and CPU readability, and confirm the asset is actually in the packed layout. Measure CPU-copy savings in the Player; the Editor can keep extra copies.
6. Pilot each asset class separately (character albedo, packed masks, normals, UI, additive glow). Compare alpha edges, decoded normals and closest camera distance. For audio, check first play, loops and crossfades under load.

### Diagnose Low FPS or a Hitch

1. Split steady frame time from outliers. Report frame interval median, p95, p99, maximum, hitch count and sample length. Keep the frames around a hitch and rule out capture or export stalls.
2. Compare the same workload with one variable changed, then restore it. Repeat each variant. Use an unprofiled run for the result and the Profiler timeline, Frame Debugger or a GPU trace for attribution.
3. On CPU, follow gather → decide → apply. Count work items, physics queries, allocations and instantiations, and check which thread ran the work.
4. For spawn or zone-load spikes, separate asset I/O from instantiation, VContainer scope build and registration. Warm only the measured working set. Cap work per frame.
5. On GPU (URP, Forward+), isolate at a fixed camera: geometry, transparent and VFX passes, shadows (cascades, additional-light shadow atlas), SSAO, and post-processing. Use the Rendering Debugger and Frame Debugger. For UI, measure canvas rebuilds by canvas and update rate.

   > [!warning] Needs review after URP migration (2026-12-25)
   > This pass list was adapted from the HDRP version. No URP capture has confirmed which passes matter here.

6. Confirm improvements in a Development Player on each target, keeping raw wall-clock intervals. Worker-thread and GPU timings can overlap; do not add them together.

### Reduce VFX Cost Without Losing Combat Information

1. Count live instances and particles by effect family. Separate enabled, emitting, visible, off-camera and draining effects. Record render mode, shared material, blend and queue, and runtime overrides.
2. Isolate one family in a fixed view. Measure simulation, render-thread submission, covered pixels and GPU pass time separately.
3. Pick the experiment that matches the cost: rate or lifetime for simulation, draw grouping for submission, less overlapping screen coverage for fill.
4. Keep hit timing, hit and parry readability, telegraphs and color cues on both bright and dark backgrounds. Let stopped effects drain. Verify reuse, owner death and scene exit.
5. Keep the change only when the gain exceeds run-to-run variation and the visual and lifecycle checks pass. Record rejected experiments beside the accepted result.

## Files

- Unity references: [Addressables build layout](https://docs.unity3d.com/Packages/com.unity.addressables@2.9/manual/BuildLayoutReport.html) · [texture platform settings](https://docs.unity3d.com/Manual/class-TextureImporter-type-specific.html).
- Addressables placement: `Assets/AddressableAssetsData/` (never change its structure) and `AssetMappingData`.

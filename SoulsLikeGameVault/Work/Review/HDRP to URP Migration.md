---
title: HDRP to URP Migration
type: plan
domains:
  - rendering
  - lighting
  - vfx
  - tooling
status: review
acceptance: pending-user
authority: advisory
updated: 2026-12-25
aliases:
  - urp-migration
tags:
  - work/plan
---

# HDRP to URP Migration

## Plan Contract

### Goal

Move the whole project from HDRP 17.4 to URP 17.4 on Unity 6000.4.7f1. After the work the HDRP package is gone, every scene, prefab and material renders with URP shaders, and the project compiles and passes its related Edit Mode tests.

### Source Research and Decisions

Inventory taken 2026-12-25, corrected by the Opus 5.6 review of the same day:

| Area | Finding |
|---|---|
| Packages | `com.unity.render-pipelines.high-definition` 17.4.0; no URP package. Shader Graph and VFX Graph 17.4.0 stay. |
| Pipeline assets | `Assets/Settings/RenderPipelines/HDRP {High Fidelity, Balanced, Performant, Editor Low Memory}.asset`, one per quality level; `Assets/Settings/HDRPDefaultResources/*`; `ProjectSettings/HDRPProjectSettings.asset`. |
| Materials (237) | 100 on `HDRP/Lit`, 1 on `HDRP/Unlit`, 74 on FantasyCastle `S_Masking.shadergraph`, about 40 on GabrielAguiar shader graphs, 11 on `Assets/Art/Shaders/GroundItemAdditive.shader`, 5 already on URP shaders, the rest TMP or built-in. No LayeredLit, no tessellation, displacement off. 220 materials embed an HDRP `AssetVersion` sub-asset. |
| Shader graphs (29) | 21 target HDRP only (19 GabrielAguiar, 16 of them with `m_SupportVFX`), 4 target URP only, 4 target all pipelines. No HDRP-only nodes. 11 graphs sample scene depth. |
| VFX graphs (18) | 17 carry HDRP data (`VFXHDRPSubOutput`); 72 `VFXURPSubOutput` entries already exist. VFX Graph creates missing sub-outputs itself. |
| Scenes and prefabs | `HDAdditionalLightData` in 11 project files and 21 third-party files; `HDAdditionalCameraData` in 5 and 6; `Volume` in 2 and 19 (project: DefaultLocation, ElevatorDemo); 14 `LocalVolumetricFog` (Zone_01 ×2, Zone_03 ×4, Zone_04 ×1, FantasyCastle scene ×7); `StaticLightingSky` in DefaultLocation, Rocks and both ACS sample scenes; one third-party `HDAdditionalReflectionData`; 2 enabled rectangle lights in DefaultLocation. No decal projectors, no custom passes, no terrain. |
| Light data | Unity 6 stores `Light.intensity` in native units already: candela for point and spot, lux for directional, nits for area. `lightUnit` is display only. |
| Volume profiles | `DefaultLocation Volume Profile`: Exposure (fixed EV100 0.8), VisualEnvironment, HDRISky, Fog (sky colour mode, mean free path about 1500), HDShadowSettings, AmbientOcclusion, Bloom, ColorAdjustments, ShadowsMidtonesHighlights, Vignette, WhiteBalance, DepthOfField. Tonemapping (ACES) comes only from `HDRPDefaultResources/DefaultSettingsVolumeProfile.asset`. A low-memory variant, `SkyandFogSettingsProfile` and third-party profiles also exist. |
| Runtime scene | `SceneService.ActivateScene` makes the target location scene active, so `DefaultLocation.unity` owns sky, fog and ambient settings. |
| Baked lighting | None in `Assets/Scenes`; ambient mode is Skybox. |
| C# | No project code uses `UnityEngine.Rendering.HighDefinition`. `QualityVolumeProfileSelector` uses only core `Volume` types and the quality level name `Editor Low Memory`. Jorjouto ACS uses HDRP behind a `HAS_HDRP` version define that switches off when the package leaves. |
| Custom shader | `GroundItemAdditive.shader` includes HDRP `ShaderVariables.hlsl`. |

Decisions:

- **No built-in converter exists.** The Render Pipeline Converter covers Built-in to URP and Built-in to HDRP only. The migration uses project-owned, temporary Editor scripts.
- **Convert in place.** Assets keep their GUIDs and paths so scene, prefab, test and spec references survive. `Mat_Gray_HDRP.mat` keeps its name; `PrototypeLevelBuilderTests` and the ProBuilder specs are not edited.
- **Both pipelines coexist during conversion.** The converter needs HDRP types to read lights, cameras and volume overrides, so the HDRP package is removed last.
- **Forward+ rendering path**, Depth Texture on and HDR on for all four URP assets.
- **One exposure constant.** EV100 = 0.8 for every project scene and prefab, which gives the light factor 1 ÷ (π × 1.2 × 2^0.8) ≈ 0.152.
- **Batch mode.** Run Unity with `-batchmode -executeMethod` while the Editor is closed; use the Pipeline CLI only if the user has the project open (`Temp/UnityLockfile`).
- **No new branch, no commits.** Work stays on `fix/character-architecture`, uncommitted, because other agents commit in this checkout. Executors stop if another writer is active. The user decides when to commit.

### Assumptions and Non-Goals

- Visual parity is not achievable automatically. The plan converts by formula and leaves final look tuning to a user acceptance pass.
- HDRP-only features are dropped, not emulated: volumetric fog and local fog volumes, physically based sky, contact shadows, micro shadowing, screen-space GI and reflections, diffusion profiles, path tracing, realtime area lights.
- Third-party demo scenes get HDRP components stripped so they hold no missing scripts; their look is not tuned.
- No gameplay code changes. No lighting bake. No performance tuning. No player or Addressables build.

### Success Criteria

1. `Packages/manifest.json` lists `com.unity.render-pipelines.universal` 17.4.0 and no HDRP package.
2. `GraphicsSettings` and all four quality levels reference URP assets; the level name `Editor Low Memory` is unchanged.
3. Batch compile finishes with 0 errors, and a forced re-import of all shader graphs, shaders and VFX graphs under active URP logs 0 shader or VFX compile errors.
4. Audit report shows: 0 materials on HDRP shaders or the error shader; 0 shader graphs without a Universal target (except deleted TMP HDRP graphs); no new missing scripts in any scene or prefab under `Assets` (2 pre-date the migration); 0 objects or sub-assets in `.unity`, `.prefab`, `.mat`, `.asset` or `.vfx` files whose script GUID belongs to the HDRP package.
5. No C#, asmdef, shader or HLSL file under `Assets` references HDRP, except Jorjouto `#if HAS_HDRP` code and its version define.
6. Batch screenshots of `MainMenu` and `DefaultLocation` (zones loaded) under URP are neither magenta nor near-black, and are saved next to the Phase 0 HDRP references.
7. Related Edit Mode tests pass: `PrototypeLevelBuilderTests` and the architecture fixtures.
8. Vault documentation no longer describes HDRP as the current pipeline.

## Execution Plan

Each Unity-touching phase runs alone: one Unity process per project.

- [x] Phase 0 — Baseline. Run one batch compile on HDRP and save the log to `Logs/urp-migration/`. Render reference screenshots of `MainMenu` and `DefaultLocation` with zones loaded (batch mode with graphics, not `-nographics`). verify: compile log has 0 errors; 2 reference images exist.
- [x] Phase 1 — Add URP beside HDRP. Add `com.unity.render-pipelines.universal` 17.4.0 to the manifest. Create `Assets/Settings/RenderPipelines/URP {High Fidelity, Balanced, Performant, Editor Low Memory}.asset` plus one `UniversalRendererData` each (Forward+, Depth Texture on, HDR on, SSAO feature where the HDRP tier had ambient occlusion). Copy shadow distance, cascade count, shadow resolution, render scale and MSAA from the matching HDRP asset and `HDShadowSettings` where an equivalent exists. Create a URP default volume profile with ACES Tonemapping, read from the HDRP default profile. Do not assign any of it yet. verify: batch compile 0 errors with both packages; new assets load.
- [x] Phase 2 — Write the converter. Add temporary Editor scripts under `Assets/Scripts/Editor/UrpMigration/` with their own asmdef referencing the HDRP and URP assemblies. Entry points: `Audit`, `ConvertMaterials`, `ConvertShaderGraphs`, `ConvertScenesAndPrefabs`, `ConvertVolumes`, `SwitchPipeline`, `Screenshot`. Every entry point writes a JSON report to `Logs/urp-migration/`. `Audit` scans `.unity`, `.prefab`, `.mat`, `.asset` and `.vfx` for HDRP-package script GUIDs, including hidden objects and sub-assets. verify: batch compile 0 errors; `Audit` reproduces the inventory counts above.
- [x] Phase 3 — Materials and shader sources (HDRP still active).
  - `HDRP/Lit` to `Universal Render Pipeline/Lit`: `_BaseColorMap`→`_BaseMap`, `_BaseColor` kept, `_NormalMap`→`_BumpMap`, `_NormalScale`→`_BumpScale`, `_EmissiveColorMap`→`_EmissionMap`, `_EmissiveColor`→`_EmissionColor` (LDR colour times a clamped intensity), surface type, blend mode, alpha clip and cutoff, double-sided to `_Cull`, tiling and offset. With a mask map: assign it to `_MetallicGlossMap` and `_OcclusionMap` (metallic R, occlusion G, smoothness A), set `_Smoothness` to 1, and apply the HDRP remap ranges by hand where they are not 0..1 (`Mat_Sword_HDRP` has `_MetallicRemapMax` 0, so it must stay non-metallic). Without a mask map, copy `_Metallic` and `_Smoothness`. Clear texture slots that point into the HDRP package.
  - `HDRP/Unlit` to `Universal Render Pipeline/Unlit`.
  - 21 HDRP-only shader graphs: add a Universal target with the matching sub-target. Copy surface type, alpha clip, render face and `m_SupportVFX` from the HDRP target and set Allow Material Override on. Keep the HDRP target until Phase 5.
  - All materials on shader graphs, including the 74 on `S_Masking`: map `_SurfaceType`→`_Surface`, `_BlendMode`→`_Blend`, `_AlphaCutoffEnable`→`_AlphaClip`, double-sided→`_Cull` (25 `S_Masking` materials are double-sided). Reset keywords and disabled shader passes, then run URP material validation.
  - Remove the HDRP `AssetVersion` sub-asset from every material.
  - Rewrite `GroundItemAdditive.shader` against URP `Core.hlsl`, same properties and blending.
  - verify: `Audit` shows 0 materials on `HDRP/*` and 0 HDRP sub-assets in materials; every converted graph lists a Universal target. Shader and VFX compile checks wait for Phase 4, because targets compile only for the active pipeline.
- [x] Phase 4 — Scenes, prefabs, volumes, pipeline switch.
  - Lights: URP intensity = `Light.intensity` × 0.152 for directional, point and spot, with no unit conversion. Copy colour, range, spot angles and shadow type. Replace each of the 2 rectangle lights with a spot or point approximation of equal flux. Remove `HDAdditionalLightData`. Record old and new values per light.
  - Cameras: replace `HDAdditionalCameraData` with `UniversalAdditionalCameraData`; enable post-processing, map anti-aliasing, keep clear mode and background colour.
  - Remove `LocalVolumetricFog`, `StaticLightingSky`, `HDAdditionalReflectionData` and any other component whose type comes from an HDRP assembly; keep the host objects and probes. Log each removal.
  - Volume profiles: rebuild each as URP overrides while keeping the profile GUID. Keep Bloom, ColorAdjustments, ShadowsMidtonesHighlights, Vignette, WhiteBalance, DepthOfField with mapped values. Drop Exposure, VisualEnvironment, sky, fog, HDShadowSettings, AmbientOcclusion, ContactShadows and other HDRP-only overrides. Apply the same rule to the low-memory profile, `SkyandFogSettingsProfile` and third-party profiles.
  - Sky, ambient and fog in `DefaultLocation.unity`: create a `Skybox/Cubemap` material from the HDRISky cubemap with an effective exposure of 0.564 (stored `_Exposure` 0.776, because the property is gamma-encoded) and assign it to `RenderSettings.skybox`. Set Trilight ambient with colours sampled from that cubemap and scaled by the same exposure, and set it as the custom reflection cubemap. Set `FogMode.Exponential` with density 1 ÷ mean free path and a colour sampled from the cubemap horizon.
  - Switch: assign the URP assets in `GraphicsSettings` and the four quality levels; set the URP global settings and default volume profile.
  - Force re-import all shader graphs, shaders and VFX graphs under active URP.
  - Process all 42 scenes and 402 prefabs through Unity APIs and save each one.
  - verify: `Audit` shows 0 HDRP components; `GraphicsSettings.currentRenderPipeline` is a `UniversalRenderPipelineAsset`; compile and re-import log 0 errors; URP screenshots pass criterion 6.
- [x] Phase 5 — Remove HDRP. Remove the HDRP target from converted shader graphs and HDRP sub-output data from VFX graphs where VFX Graph does not drop it on import. Delete the four HDRP assets, `Assets/Settings/HDRPDefaultResources/`, `ProjectSettings/HDRPProjectSettings.asset` and the two TMP HDRP shader graphs if nothing references them. Run the final `Audit` and screenshots, then delete `Assets/Scripts/Editor/UrpMigration/` and remove the HDRP package from the manifest. verify: success criteria 1–6; a batch compile after package removal has 0 errors and a missing-script scan through a one-off `-executeMethod` or the log shows none.
- [x] Phase 6 — Tests and documentation. Run `Tools/Tests/Run-EditModeTestsBatch.ps1 -TimeoutMinutes 20` for `PrototypeLevelBuilderTests` and the architecture fixtures. Update `Knowledge/Guides/Performance/Optimization Cookbook.md`, `Knowledge/Architecture/Project Organization.md`, `Hot Path Protection.md` and the registry signal `HDRP cost`. Move `HDRP Optimization Verification and Execution` to `History/Superseded/` with a closure note. Mark `Lighting Bake Plan` and `DefaultLocation Memory Optimization` for review. Write an implementation record and add the visual checks to `Work/User Acceptance Queue.md`. verify: tests executed count above 0 with 0 failures; notes updated.

## Execution Notes — 2026-12-25

Phases 0–6 are done. Only user acceptance is left: [[Work/User Acceptance Queue]]. Results and counts: [[History/Records/2026-12-25 HDRP to URP Migration]]. All work is on `fix/character-architecture` in commit `e76deade`.

Deviations from the plan:

- **Skybox exposure is 0.564, not 0.68.** The first value omitted HDRP's 1/1.2 sky factor. The material stores 0.776 because `_Exposure` is a gamma property.
- **17 of the 18 VFX graphs carry HDRP data**, not 16.
- **The `AssetVersion` strip moved from Phase 3 to Phase 5.** Phase 5 stripped it from 116 materials; 0 return after reimport.
- **Only changed files were saved:** 37 scenes and 36 prefabs, not all 42 scenes and 402 prefabs.
- **Rectangle lights became 150° spot lights** of equal flux, 6 across the project and third-party files.
- **Phase 5 removed the HDRP target from 23 shader graphs, not 21.** They are the 19 remaining formerly HDRP-only graphs plus `S_Masking`, `S_Decal`, `S_FireSheet_01` and `TriplanarShader`. The other 2 HDRP-only graphs were the unreferenced TMP HDRP ones, now deleted. 27 graphs remain, all with a Universal target.
- **VFX Graph does not drop HDRP sub-outputs on import**, so Phase 5 removed 103 `VFXHDRPSubOutput` entries from 17 `.vfx` files.
- **Criterion 4 now says "no new missing scripts".** Two existed before the migration: third-party `Demo Base Move.unity` and `StarterAssets/Readme.asset`.

An independent review after execution found no blocker. Its fixes: a hidden HDRP object removed from `FC_HDRP_Scene.unity`, Depth Texture Mode set to After Opaques on all four URP renderers, and the orphaned `UserSettings/HDRPUserSettings.asset` deleted.

Guidance extraction: [[Knowledge/Guides/Performance/Optimization Cookbook]], [[Knowledge/Guides/Performance/Hot Path Protection]] and [[Knowledge/Architecture/Project Organization]] already describe URP. Check for further reusable rules before this plan closes.

## Risks and Rollback

| Risk | Mitigation |
|---|---|
| Shader Graph internals are closed to project assemblies | Use reflection on `UnityEditor.ShaderGraph` types or edit the graph JSON; verify each graph imports under URP in Phase 4. |
| Light conversion looks wrong | One documented factor; per-light old and new values are logged for tuning; user acceptance pass. |
| Missing scripts after package removal | Every HDRP-assembly component and sub-asset is removed in Phases 3–4 while HDRP is still installed; the final audit runs before removal and a missing-script scan after. |
| Scene compiles but renders black or magenta | Mandatory batch screenshots before and after, checked for magenta and near-black frames. |
| Batch run hangs on a dialog | Never call dialog APIs; cap each run with a wall-clock timeout and read the log before any retry. |

Rollback: restore only the paths the migration changed, taken from `git status` at that moment (`Packages/`, `ProjectSettings/`, `Assets/Settings/`, converted assets, `Assets/Scripts/Editor/UrpMigration/`). Do not run a blanket `git restore .` or `git clean`: other agents share this checkout.

## Validation

- Batch compile and re-import logs per phase in `Logs/urp-migration/`.
- Converter JSON reports: audit before, audit after, per-light and per-material tables.
- HDRP and URP screenshots of `MainMenu` and `DefaultLocation`.
- Edit Mode tests named in Phase 6, with executed count and failures.
- Gaps: Play Mode coverage, the final visual look, camera stacking, MPUIKit and Cinemachine behaviour under URP, and a player or Addressables build are not validated by agents. They go to the user acceptance queue.

## Execution Handoff

- Context keys: `code-rules`, `clean-architecture`, `unity-cli`, `unity-testing`, `test-guidelines`.
- C# edits go through Serena symbol tools; assets go through Unity APIs and are saved in the same operation.
- Executors: sequential Opus 5.6 subagents, one per phase group (0–2, 3, 4, 5–6), plus one parallel documentation writer for the vault part of Phase 6 and a final independent reviewer.
- User decisions left after execution: look tuning of lights, sky and post-processing; when to commit the migration.

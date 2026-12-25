---
title: 2026-12-25 HDRP to URP Migration
type: implementation-record
domains:
  - rendering
  - lighting
  - vfx
  - tooling
status: done
authority: historical
updated: 2026-12-25
aliases: []
tags:
  - history/change
---

# 2026-12-25 HDRP to URP Migration

## Implementation Record Contract

### Outcome

The project renders with URP 17.4.0 instead of HDRP 17.4.0 on Unity 6000.4.7f1. Materials, shader graphs, lights, cameras and volume profiles are converted, and the HDRP package is removed. Compile, audit and the related Edit Mode tests pass. **User acceptance is still open:** nobody has checked the result in Play Mode or tuned the look. Plan: [[Work/Review/HDRP to URP Migration]]; checks: [[Work/User Acceptance Queue]].

The work is uncommitted on `fix/character-architecture`, base commit `d1a84c60`.

### Why

The plan's goal is to move the whole project to URP and remove the HDRP package. Unity has no built-in HDRP to URP converter, so the migration used temporary Editor scripts. They are deleted.

### Changed Files and Assets

- **Pipeline:** four URP assets with renderers in `Assets/Settings/RenderPipelines/` (`URP High Fidelity`, `URP Balanced`, `URP Performant`, `URP Editor Low Memory`): Forward+, Depth Texture on, HDR on. All renderers except `Editor Low Memory` have the SSAO feature. Also `URP Default Volume Profile` (ACES tonemapping) and `URP Global Settings`. Quality level names are unchanged.
- **Materials (237):** 100 `HDRP/Lit` → `URP/Lit`, 1 `HDRP/Unlit` → `URP/Unlit`. 116 shader-graph materials had surface, blend, alpha-clip and cull state mapped, including 25 double-sided `S_Masking` materials. New baked texture: `Mat_Sword_HDRP_MaskMap.png`.
- **Shaders, conversion:** 21 HDRP-only shader graphs got a Universal target. 18 GabrielAguiar graphs and TMP HDRP UNLIT use Universal Unlit; `GlowShader` and TMP HDRP LIT use Universal Lit. `Assets/Art/Shaders/GroundItemAdditive.shader` is rewritten for URP.
- **Shaders, HDRP removal:** the HDRP target is gone from 23 graphs: the 19 remaining formerly HDRP-only ones plus `S_Masking`, `S_Decal`, `S_FireSheet_01` and `TriplanarShader`, which keep their BuiltIn target. The two unreferenced TMP HDRP graphs are deleted. 27 graphs remain, all with a Universal target.
- **Material sub-assets:** HDRP `AssetVersion` stripped from 116 materials; 0 return after reimport.
- **VFX graphs:** 103 `VFXHDRPSubOutput` entries removed from 17 `.vfx` files, because VFX Graph keeps unknown sub-outputs on purpose. Every output keeps one valid sub-output; 0 dangling file IDs.
- **Scenes and prefabs:** 37 scenes and 36 prefabs changed. 791 lights converted; 83 cameras got `UniversalAdditionalCameraData`.
- **Volume profiles:** 7 rebuilt as URP overrides.
- **`DefaultLocation`:** `Assets/Settings/RenderPipelines/DefaultLocation Skybox.mat` (`Skybox/Cubemap`) from the HDRI, Trilight ambient sampled from the cubemap, custom reflection cubemap, exponential fog with density 0.000667.
- **Deleted:** the four HDRP pipeline assets, `Assets/Settings/HDRPDefaultResources/`, `ProjectSettings/HDRPProjectSettings.asset`, `SkyandFogSettingsProfile.asset` (empty, unreferenced), the HDRP global-settings entry in `GraphicsSettings.asset`, and the temporary converter scripts.
- **Packages:** HDRP and its config package removed from the manifest and lock file; URP 17.4.0 is present.

| Removed component | Count |
|---|---|
| `HDAdditionalLightData` | 532 |
| `HDAdditionalCameraData` | 58 |
| `LocalVolumetricFog` | 14 |
| `StaticLightingSky` | 4 |
| `HDAdditionalReflectionData` | 3 |

### Decisions and Tradeoffs

- **Converted in place.** GUIDs and paths are kept, so `Mat_Gray_HDRP.mat` keeps its name.
- **One light factor, 0.15235** = 1 ÷ (π × 1.2 × 2^0.8), from the fixed exposure EV100 0.8 in `DefaultLocation`. No unit conversion: Unity 6 stores candela and lux natively.
- **Rectangle lights:** 6 became 150° spot lights of equal flux.
- **Skybox exposure:** 0.564 effective, stored as 0.776 because `_Exposure` is a gamma property. The plan's first value, 0.68, omitted HDRP's 1/1.2 sky factor.
- **Volume mapping:** Bloom intensity is 2^x − 1. Depth of Field changed from Manual to Gaussian and stays inactive. HDRP-only overrides are dropped (Exposure, VisualEnvironment, sky, fog, HDShadowSettings, AmbientOcclusion, ContactShadows and others).
- **Dropped features with no URP equivalent:** volumetric fog and local fog volumes, physically based sky, contact shadows, micro shadowing, screen-space GI and reflections, diffusion profiles, path tracing, realtime area lights, automatic and physical exposure.
- **Dropped texture slots:** eight materials lost slots HDRP had ignored: `GridBlue_01_Mat`, `GridOrange_01_Mat`, `GridWhite_01_Mat`, `M_Armature_Arms`, `M_Armature_Body`, `M_Armature_Legs`, and DoubleL `Floor` and `Floor Material`.

### Validation Evidence

Final checks after the HDRP package was removed:

- **Compile:** batch compile has 0 errors.
- **Reimport:** a forced reimport of 44 shaders and graphs and 18 VFX graphs logged 0 errors, default variants only.
- **Materials:** 238 checked, 0 on a broken or HDRP shader.
- **Scenes and prefabs:** 42 scenes and 402 prefabs scanned; 0 HDRP script GUID references. The 2 missing scripts pre-date the migration: third-party `Demo Base Move.unity` and `StarterAssets/Readme.asset`.
- **Edit Mode tests:** 29 executed, 29 passed, 0 failed (`PrototypeLevelBuilderTests` 19, `DependencyDirectionTests` 4, `AssetKeyTests` 3, `ScopeRegistrationTests` 3).
- **`DefaultLocation` screenshot:** no magenta. Mean luminance is 0.1127 (HDRP 0.125); the near-black fraction is 0.206 (HDRP 0.126).
- **`MainMenu` screenshot:** no magenta. About 93% of the frame is black under both pipelines, so it proves only that the UI renders.
- **Scripts:** no C# file under `Assets/Scripts` changed.
- Logs, JSON reports and screenshots: `Logs/urp-migration/`.

An independent review after execution, the same day, found no blocker:

- All 17 changed VFX files and all 27 graphs are structurally valid.
- Every light and prefab override was scaled exactly once (ratio 0.1524), except the 6 rectangle-to-spot conversions.
- Fixes applied after the review: a hidden HDRP `SceneObjectIDMapSceneAsset` object removed from third-party `FC_HDRP_Scene.unity`; Depth Texture Mode set to After Opaques on all four URP renderers; orphaned `UserSettings/HDRPUserSettings.asset` deleted. The depth fix matters most on `Editor Low Memory`: without SSAO, URP would copy depth after transparents and break depth-fade effects.

Not validated:

- Play Mode, Cinemachine at runtime, camera stacking, and MPUIKit under URP.
- Non-default shader variants and VFX playback.
- The look of any scene except `MainMenu` and `DefaultLocation`.
- Player and Addressables builds.
- The first interactive Editor session. It will create `ProjectSettings/URPProjectSettings.asset` and reimport materials.

Known visual differences in `DefaultLocation`:

- Shadows are visibly crushed compared with HDRP. The floor is brighter and bluer, and the carpet shows less detail.
- The rose window is white instead of warm gold.
- The item glow is thinner and greenish.
- Bloom runs hotter: URP adds it, HDRP blended it.
- Additional-light shadows lose resolution. With zones loaded, 17 spot and 10 point lights cast shadows: up to 77 maps at the 1024 tier in a 4096 atlas, so URP downscales them.

Known risks elsewhere:

- Emission on lit shader graphs (`GlowShader`, `S_FireSheet_01`, `S_Masking`) is not exposure-scaled and may look about 2× too bright.
- Third-party demo scenes use the same light factor. Playground and four VFXGraph scenes may be too bright; DoubleL and ACS scenes may be too dark.
- `vfx_SC_DragonAttack_v1` and `vfx_SC_DragonAttack_v2` hold a very large light override (15235).
- `PreviewRenderService.cs:58` creates a light at intensity 1.0, outside the conversion. Item and character previews may look wrong.
- `FC_HDRP_Scene` keeps about 209 inert overrides aimed at removed HDRP light components.

### Documentation Updated

[[Knowledge/Guides/Performance/Optimization Cookbook]], [[Knowledge/Guides/Performance/Hot Path Protection]], [[Knowledge/Architecture/Project Organization]], [[Knowledge/Architecture/Project Overview]], [[Meta/Agent Context Registry]]. [[History/Superseded/Plans/HDRP Optimization Verification and Execution]] is superseded. [[Work/Plans/Lighting Bake Plan]] and [[Work/Plans/DefaultLocation Memory Optimization]], [[Work/Plans/ProBuilder Integration and Agent Skills]], [[Research/Render Settings and Performance Audit]] and [[Research/DefaultLocation Rendering and Bake Audit]] are marked for review. `.agents/skills/soulslike-probuilder/references/setup.md` now names URP.

### Follow-Up

- The user clears the checks in [[Work/User Acceptance Queue]]; then [[Work/Review/HDRP to URP Migration]] closes.
- The user decides on look tuning and when to commit.

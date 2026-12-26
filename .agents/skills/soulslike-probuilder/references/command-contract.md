# Command contract

Implemented in `Assets/Scripts/Editor/Automation/ProBuilder/`. Verified on
2026-12-25 with Unity `6000.4.7f1`, `com.unity.pipeline` `1.1.0`, and
ProBuilder `6.1.2`, through the CLI and MCP. The live schema
(`unity command probuilder`) wins if it differs.

## Commands

| CLI | MCP tool | Effect |
| --- | --- | --- |
| `unity command probuilder status` | `probuilder_status` | Read-only |
| `unity command probuilder build --spec <json> --scene <scene> [--preview true]` | `probuilder_build` | Writes one scene and its metadata; nothing with `--preview true` |
| `unity command probuilder inspect --scene <scene> [--element <id>]` | `probuilder_inspect` | Read-only |
| `unity command probuilder validate --spec <json> --scene <scene>` | `probuilder_validate` | Read-only |

Pass `--project-path .` always and `--json` for machine-readable output.

With the project closed, run build, validate and inspect in batch mode. The
results are `[ProBuilder ...]` JSON lines in the log; a failure exits with 1:

```powershell
Unity.exe -batchmode -quit -projectPath <project> -logFile <log> `
  -executeMethod SoulsLike.Editor.Automation.ProBuilder.ProBuilderBatch.BuildAndValidate `
  -levelSpec Assets/Prototypes/ProBuilder/Specs/combat-traversal-graybox.json `
  -levelScene "Assets/Prototypes/ProBuilder/Scenes/Combat Traversal Graybox.unity"
```

A batch Editor started without `-quit` also serves the CLI and MCP commands.
Stop it with `unity command editor quit --project-path .`.

## Scope and ownership

- `--scene` must be a `.unity` file directly inside
  `Assets/Prototypes/ProBuilder/Scenes`.
- `Assets/Prototypes/ProBuilder/Metadata/<scene name>.asset` records the owning
  `specId`, the root, and for each element its `GlobalObjectId`, spec hash and
  content hash. The scene holds no authoring component besides `ProBuilderMesh`.
- A scene without that record, a record without its scene, or a scene owned by
  another `specId` is refused.
- Objects the record does not list are never changed or deleted.

## Spec

Start from `../templates/level-spec.example.json`. Unknown fields, missing
fields, duplicate IDs and unknown references are rejected.

- Metres, +Y up. `position` is the **bottom centre** of the element, relative to
  the level root at the world origin. `yawDegrees` rotates around +Y.
- `dimensions` are mesh size; transform scale stays one.
- IDs are kebab-case. Limits: 256 elements, 64 steps per staircase.

| `kind` | Extra fields | Result |
| --- | --- | --- |
| `floor`, `platform`, `wall` | - | One box |
| `doorway` | `openingWidth`, `openingHeight` | Two jambs and a lintel; the opening is centred on X and starts at the floor |
| `stairs` | `stepCount` | Solid straight stairs rising along local +Z |
| `ramp` | - | Solid wedge rising along local +Z |
| `marker` | no `dimensions` or `materialRole` | Empty placeholder object |

Every mesh part is an editable `ProBuilderMesh` with a non-convex static
`MeshCollider` on the Default layer. Materials must target the active render
pipeline. `connections` are checked for known IDs only, not for walkability.
`validate` → `ramp-step` fails a ramp when the surface at either end, up to 0.1 m
beyond it, is more than the player's 0.30 m step above or below. It probes the centre
line only, and an end that joins nothing passes.

## Build behaviour

1. Validate the spec, scope, clean scenes and manual edits before any write.
2. Create missing elements, rebuild those whose spec hash changed, delete recorded
   elements that left the spec. An updated element keeps its root GameObject and
   `GlobalId`; its mesh parts are recreated.
3. Save the scene, then the metadata. An unchanged spec writes nothing.

A target that was not open is opened additively and closed again. The first build
of a new scene replaces an open untitled scene, because Unity cannot add a scene
next to one; the new scene then stays open.

## Results

- `status`: `PackageVersion`, `RenderPipeline`, `SchemaVersion`, `Kinds`,
  `SceneFolder`, `MetadataFolder`.
- `build`: `SpecId`, `ScenePath`, `Preview`, `Created`, `Updated`, `Removed`,
  `Unchanged` (element IDs), `ChangedAssets` (paths), `HasChanges`.
- `inspect`: one record per element with `ElementId`, `GlobalId`, `Found`,
  `ManuallyEdited`, `TopologyRevision`, `Position`, `BoundsMin`, `BoundsMax`
  (world), and `Parts` (`Name`, `VertexCount`, `FaceCount`, `Materials`,
  `Collider`, `ColliderEnabled`).
- `validate`: `SpecId`, `ScenePath`, `Checks` (`Name`, `Failures`, `Passed`),
  `NotRun`, `Passed`.

An expected failure exits with 6 and returns `Code` and `Details`:

| `Code` | Meaning |
| --- | --- |
| `SPEC_INVALID` | `Details` lists the errors. Nothing was opened or written |
| `TARGET_OUT_OF_SCOPE` | Path outside the folder, or a scene this spec does not own |
| `BLOCKED_DIRTY_SCENE` | `Details` lists loaded scenes with unsaved changes |
| `MANUAL_EDIT_CONFLICT` | `Details` lists owned elements that were edited or deleted by hand. Nothing was written |
| `ELEMENT_NOT_FOUND` | `inspect --element` names an element the scene does not own |
| `SAVE_FAILED` | Unity did not save the scene |

A failed `validate` exits with 6 and still returns its full result.
There is no `PACKAGE_UNAVAILABLE`: without ProBuilder the commands do not compile.

## Reconciling a manual edit

One edited element stops the whole build. Either revert the edit (undo or version
control), or stop generating that scene and keep it as hand-made. There is no
command that adopts an edit. Do not edit or delete the metadata asset to force a
build.

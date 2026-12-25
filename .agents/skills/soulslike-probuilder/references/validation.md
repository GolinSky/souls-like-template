# Validation and evidence

After a build, run `probuilder validate`, then repeat the build and confirm
`HasChanges` is `false`. For a change to the builder code, run the Edit Mode
fixture `PrototypeLevelBuilderTests`
(`pwsh -File Tools/Tests/Run-EditModeTestsBatch.ps1 -Filter "PrototypeLevelBuilderTests"`
with the project closed).

With an open Editor, inspect every loaded scene with
`unity command scene list_open` or `unity command assert_test_ready` before a scene reload or test. A dirty
untitled scene blocks the operation; never open another scene to escape it.
Follow the repository's asynchronous and time-boxed test protocol for Edit Mode.
Normal validation does not run Play Mode tests.

Inspect the spec boundary, ownership metadata, element identities, mesh topology,
material references, transform/bounds, collider shapes, and persisted paths.
Verify a doorway's collision opening independently of its rendered opening.
Check repeat generation, targeted updates, manual edits, removed elements,
partial-save recovery, and reload persistence only when that validation is
authorized. An unchanged build must not churn scene or mesh references.

Separate follow-up gameplay work covers the actual controller, rolls, stair
snapping, ramp slopes, camera obstruction, lock-on framing, and enemy navigation.
No navigation bake or duplicate player/bootstrap is implied by a geometry build.
Keep placeholders visibly named as placeholders and report missing integrations.

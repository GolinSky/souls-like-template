---
title: User Acceptance Queue
type: index
domains:
  - project-management
status: current
authority: required
context_keys:
  - acceptance-queue
tags:
  - vault/index
updated: 2026-12-26
---

# User Acceptance Queue

Checks only the user can perform for plans and issues in `Work/Review/`. Agents never enter Play Mode to clear a gate. Rules: [[Meta/Vault Guide#Acceptance Stage]].

## How to Use

- One `##` heading per note in review; one line per open gate: `- [ ] [[Work/Review/<Note>]] — <what to check in game>`.
- The user confirms a gate → remove its line. No lines left for a note → close it per the Acceptance Stage rules.
- A failed gate → remove its lines and move the note back to active work.

## Open Gates

### Clean Architecture Refactor Waves

- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — scope parents (`ce00f82b`), do this first: boot to the main menu; it appears and its buttons work. Load `DefaultLocation`; the HUD appears and the inventory opens. The Console shows no errors.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W1: play the main route once (main menu, load, fight, grace, inventory and equipment, death and respawn); nothing should differ from before.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W2: boot to main menu, load `DefaultLocation`; nothing should differ.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W3: open every menu screen once (main menu, pause, settings, system, inventory, equipment, status, level up, grace, travel, cheats); nothing should differ.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W4: main route, one enemy fight, ladder, elevator, grace rest, inventory; nothing should differ.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W5: move, sprint, roll, lock on, and move while paused; block, parry, stagger and critical-hit an enemy; pick up an item and runes (HUD shows both); use a ladder, elevator and grace; die in an elevator shaft and respawn; quit and resume at the saved position; nothing should differ.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W6: watch an enemy patrol and wait at its points; get seen, fight it (approach, circling, combos, turning), hide until it searches and returns home, pull it past its leash, climb a ladder so it follows, kill it by hit and by critical; fight a group. As the player: attack, charge, roll, jump, parry, block with shield and weapon, combat sprint, swap weapons, drink a flask and get hit while drinking, die and respawn. Nothing should differ, and GC per frame in the group fight should not rise.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W7: move, attack, roll and use a ladder; pause while moving and resume; die and respawn. In inventory and equipment, select a weapon (scaling letters, requirement colours: red when unmet) and equip or remove items (equip load changes the same way in inventory, equipment and status). Open graphics settings and change the resolution. Nothing should differ.

- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, screens (`62cfbff1`): open and close every menu, travel to a grace and confirm the popup (Yes and No both work), then go to the main menu and back into the game twice. Everything still opens and reacts, and the Console shows no errors.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, spawning (`3eb8e77f`): start the game, respawn once, and spawn an enemy from the cheats menu. Player and enemies appear as before. (The fix itself only acts when creation fails; an automated test covers that.)
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, bake tool (`3c03df33`, Editor only): at your next light bake, open `Assets/Scenes/DefaultLocation/bake_progress.txt` afterwards. It holds the progress lines; if the file was locked, the Console shows a warning and the bake continues.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, input (`e9bfe5fe`): pause and unpause mid-attack and mid-roll; die during an attack; pause while on a ladder and unpause. Also start a grace rest while holding a movement key. While paused you can walk but not act, a ladder holds you still, and no action fires late.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, camera (`a7ad4356`): lock on, circle the enemy, let it move, kill it while locked, lock on again and unlock by hand, and walk out of range. The camera follows and releases as before.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, parry (`6de15252`): parry an enemy attack, and do a light and a heavy attack. The Console shows no errors.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, layout (`212f1196`): open level up and status at 16:9, then at a different window shape. Both screens stay centred and scale to fit.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, bars (`cfa91a93`): take damage, use stamina and hit an enemy. The bar drops at once and the trailing bar follows about one second later, on the HUD and above the enemy.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, ground items (`ccc7e7d4`, Editor only): run `Tools > SoulsLike > Build Ground Item` and check the item still glows. The menu rebuilds the prefab and materials, so discard the changes in git if you do not want them.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W8, gameplay clock (`824a809a`..`826828c9`): travel between two graces in different scenes, and go to the main menu and back. Right after each load, roll, jump and backstab an enemy, let an enemy attack several times, punch and drink on a ladder, and pull an elevator lever. Attack pauses, cooldowns and the lever return feel as before, and nothing hangs. Then open the menu in the middle of a fight: enemies keep attacking at the same pace.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W10, Core assembly (`3b3e6fed`): open the Editor once; the Console shows no compile errors. Open the `Character`, enemy and scope prefabs (`Assets/Prefabs/Models`, `Assets/Prefabs/View/VContainer`): none shows a missing script. Then enter the main menu and load `DefaultLocation`.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W10, Platform assembly (`e4a5005e`..`0f7d0e73`): open the Editor once; the Console shows no compile errors and no missing script. From the main menu, load `DefaultLocation`, then travel to a grace in another scene. Change a graphics, an audio and a camera setting, restart, and check they are kept. Open the inventory and equipment screens: they look as before. No character preview is expected there, because nothing in the game starts `PreviewRenderService`.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W10, Gameplay assembly (`514e6c50`..`daac0094`): open the Editor once; the Console shows no compile errors. The `Character` and enemy prefabs show no missing script, and the states of their Animator controllers still list their behaviours. Then play the main route: move, sprint, roll, jump, attack, block and parry, take damage and die, one enemy fight, a ladder, an elevator, a grace rest, and pick up an item. All feel as before. Rebuild the Addressables content before a player build.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W10, Ui assembly (`743c2682`..`423f58ad`): open every menu screen, the HUD, the inventory and the equipment screen. Rest at a grace and die once: each fade goes fully to black and back. All look as before.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W10, Flow assembly (`243cf624`): boot to the main menu, load `DefaultLocation`, travel to a grace in another scene, and return to the main menu. The Console shows no errors.
- [ ] [[Work/Review/Clean Architecture Refactor Waves]] — W10, Composition assembly (`bc10e6e2`): the scope prefabs in `Assets/Prefabs/View/VContainer` show no missing script, and the player and the enemies spawn. Rebuild the Addressables content before a player build.

### Architecture Lifecycle Remediation and Local Validation

- [ ] [[Work/Review/Architecture Lifecycle Remediation and Local Validation]] — fades (`aeece797`): rest at a grace, leave, rest again; then die and respawn. Each fade finishes, the grace menu appears after the fade, and the screen never stays black.
- [ ] [[Work/Review/Architecture Lifecycle Remediation and Local Validation]] — scene requests (`6eb47b26`): press Play twice quickly in the main menu, and confirm a travel twice quickly. One load runs and you arrive at the first destination. An error in the Console for the second request is expected.
- [ ] [[Work/Review/Architecture Lifecycle Remediation and Local Validation]] — checkpoint (`27dd8a36`): travel to a grace, quit to the menu and press Play. You resume at that grace.
- [ ] [[Work/Review/Architecture Lifecycle Remediation and Local Validation]] — cross-scene respawn (`cb27f011`): die in the scene of your last grace: you respawn there without a load. Then force the other case: back up `%USERPROFILE%\AppData\LocalLow\DefaultCompany\SoulsLikeTemplate\CharacterSpawn.json`, travel to Default Location, leave the grace, set `LastGraceId` to `1` (Workshop) in that file while the game runs, and die. The screen fades, Workshop loads, and you sit at its grace.

### ProBuilder Integration and Agent Skills

- [ ] [[Work/Plans/ProBuilder Integration and Agent Skills]] — decide the return ramp: it meets the platform edge 0.45 m below the platform top (step limit 0.30), so walking up should be blocked. Fix the spec, or keep it one-way.
- [ ] [[Work/Plans/ProBuilder Integration and Agent Skills]] — walk `Assets/Prototypes/ProBuilder/Scenes/Combat Traversal Graybox.unity` with the real player (the scene has no player, camera or light): doorway passage, stairs up and down, ramp, repeated rolls, camera in the 2.4 m corridor, lock-on.

### HDRP to URP Migration

The migration is complete (commit `e76deade`). Known differences: [[History/Records/2026-12-25 HDRP to URP Migration]].

- [ ] [[Work/Review/HDRP to URP Migration]] — first Editor open: let materials reimport; nothing is pink and the Console shows no errors. Unity creates `ProjectSettings/URPProjectSettings.asset`.
- [ ] [[Work/Review/HDRP to URP Migration]] — `DefaultLocation` interior: accept or tune shadow darkness, the brighter and bluer floor, carpet detail, the rose window (white, was warm gold), item glow (thinner, greenish) and bloom (hotter).
- [ ] [[Work/Review/HDRP to URP Migration]] — `DefaultLocation` outdoors: accept or tune sky brightness and distance fog; volumetric and local fog are gone.
- [ ] [[Work/Review/HDRP to URP Migration]] — `MainMenu`: background, lighting and text look right.
- [ ] [[Work/Review/HDRP to URP Migration]] — character and enemy materials in play: armor, skin, weapons and bow; no pink, no wrong transparency or missing faces.
- [ ] [[Work/Review/HDRP to URP Migration]] — VFX in play: slashes, level-up, fire, barrier, trails and ground-item glow; check colour, brightness and depth fade.
- [ ] [[Work/Review/HDRP to URP Migration]] — UI: open every menu and the HUD; MPUIKit shapes and TMP text draw correctly.
- [ ] [[Work/Review/HDRP to URP Migration]] — Cinemachine cameras: follow, lock-on and any transitions; post-processing is on and no camera layer is missing.
- [ ] [[Work/Review/HDRP to URP Migration]] — switch through all quality levels; on `Editor Low Memory` the volume profile swaps to the low-memory one, and swaps back on leaving.
- [ ] [[Work/Review/HDRP to URP Migration]] — player build: build it, load `DefaultLocation`, and compare it with the Editor; no pink materials or missing effects.
- [ ] [[Work/Review/HDRP to URP Migration]] — `DefaultLocation` shadow resolution: 17 spot and 10 point lights need up to 77 shadow maps at the 1024 tier in a 4096 atlas, so URP downscales them. Accept the result, or choose an 8192 atlas or lower tiers.
- [ ] [[Work/Review/HDRP to URP Migration]] — item and character previews: check brightness. `PreviewRenderService.cs:58` creates its light at intensity 1.0, which the conversion did not scale.
- [ ] [[Work/Review/HDRP to URP Migration]] — third-party `FC_HDRP_Scene`: decide whether to keep or clean about 209 inert overrides aimed at removed HDRP light components.

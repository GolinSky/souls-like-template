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
updated: 2026-12-25
---

# User Acceptance Queue

Checks only the user can perform for plans and issues in `Work/Review/`. Agents never enter Play Mode to clear a gate. Rules: [[Meta/Vault Guide#Acceptance Stage]].

## How to Use

- One `##` heading per note in review; one line per open gate: `- [ ] [[Work/Review/<Note>]] — <what to check in game>`.
- The user confirms a gate → remove its line. No lines left for a note → close it per the Acceptance Stage rules.
- A failed gate → remove its lines and move the note back to active work.

## Open Gates

### Clean Architecture Refactor Waves

- [ ] [[Work/Plans/Clean Architecture Refactor Waves]] — W1: play the main route once (main menu, load, fight, grace, inventory and equipment, death and respawn); nothing should differ from before.
- [ ] [[Work/Plans/Clean Architecture Refactor Waves]] — W2: boot to main menu, load `DefaultLocation`; nothing should differ.
- [ ] [[Work/Plans/Clean Architecture Refactor Waves]] — W3: open every menu screen once (main menu, pause, settings, system, inventory, equipment, status, level up, grace, travel, cheats); nothing should differ.
- [ ] [[Work/Plans/Clean Architecture Refactor Waves]] — W4: main route, one enemy fight, ladder, elevator, grace rest, inventory; nothing should differ.

### ProBuilder Integration and Agent Skills

- [ ] [[Work/Plans/ProBuilder Integration and Agent Skills]] — decide the return ramp: it meets the platform edge 0.45 m below the platform top (step limit 0.30), so walking up should be blocked. Fix the spec, or keep it one-way.
- [ ] [[Work/Plans/ProBuilder Integration and Agent Skills]] — walk `Assets/Prototypes/ProBuilder/Scenes/Combat Traversal Graybox.unity` with the real player (the scene has no player, camera or light): doorway passage, stairs up and down, ramp, repeated rolls, camera in the 2.4 m corridor, lock-on.

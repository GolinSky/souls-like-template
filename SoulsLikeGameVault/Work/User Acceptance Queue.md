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

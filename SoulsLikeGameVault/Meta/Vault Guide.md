---
title: Vault Guide
type: guide
domains:
  - documentation
status: current
authority: required
verified: 2026-09-07
source_commit: fcaf410d
context_keys:
  - vault-usage
tags:
  - agent/context
  - vault/rules
updated: 2026-12-15
---

# Vault Guide

## Agent Retrieval Workflow

1. Infer concrete task signals: domain (`ui`, `character`, `animation`), work kind (`implementation`, `research`, `issue`), and affected asset or symbol.
2. Read [[Meta/Agent Context Registry]]. Resolve an exact key when supplied; otherwise match the task signals column literally.
3. Load all directly matching `required` entries, then only the relevant `advisory` or `evidence` entries. Use the vault outline and read only registered headings.
4. If the task names a plan, issue, research package, or implementation record, load the work-routing context and locate an exact title, alias, or path match only in its lifecycle folder. Execute only an explicitly requested plan with status `ready` or `in-progress`.
5. Validate advisory architecture claims against live source, serialized assets, and current tool output. Report conflicts rather than guessing.
6. Write the resulting artifact to the matching lifecycle folder using a template. After implementation, update the canonical architecture note and create one concise implementation record.

Frontmatter and tags help discovery. They do not grant policy authority; only the registry does.

## Note Lifecycle

```text
Research package -> reviewed plan -> active issue or implementation -> review (user acceptance) -> implementation record
                          |                                                                        |
                          +------------------------- updates architecture/GDD ---------------------+
```

- Research begins in `Research/` and ends with an evidence-backed handoff suitable for external review.
- Approved executable work lives in `Work/Plans/`. Bugs and unresolved defects live in `Work/Issues/`. Work that waits only for user acceptance lives in `Work/Review/` (see `Acceptance Stage`).
- Completed work produces a small record in `History/Records/` and updates the relevant current architecture note. Move completed issues to `History/Closed Issues/` and completed plans to `History/Completed Plans/`. Preserve validation limitations and explicitly identify user-directed closure; neither missing historical tests nor stale checklists reopen completed work.
- Superseded material moves to `History/Superseded/`; retain distinct historical variants. Delete redundant notes only when authorized.
- `Knowledge/` contains `Architecture/`, `Game Design/`, and `Guides/`. `Meta/` contains vault instructions, the registry, catalogs, and `Templates/`. `Research/` retains investigations and their evidence packages.
- Catalogs derive status lists from frontmatter. Home and index notes explain purpose and decisions; do not maintain duplicate exhaustive status lists.

## Naming Rules

- Use human-readable Title Case filenames with spaces: `Character System.md`, not `CHARACTER_SYSTEM_ARCHITECTURE.md`.
- Put the note kind in frontmatter instead of repeating it in every filename. Add a suffix only when it prevents ambiguity, such as `System Audit`.
- Prefer stable names. Preserve old technical names as YAML `aliases` when they are useful search terms.
- Use one canonical note for current architecture per system. Proposed designs, audits, and implementation history remain separate and link back to it.
- Use vault-relative wikilinks. Do not use `file:///` links or machine-specific absolute paths.

## Properties and Tags

Every maintained note uses these atomic properties:

| Property | Shape | Purpose |
|---|---|---|
| `title` | text | Human title. |
| `type` | text | `architecture`, `game-design`, `guide`, `research`, `plan`, `issue`, `implementation-record`, `index`, `template`, or `archive`. |
| `domains` | list | Systems affected by the note. |
| `status` | text | `current`, `draft`, `open`, `ready`, `in-progress`, `blocked`, `review`, `done`, `needs-review`, `proposed`, `superseded`, or `archived`. |
| `acceptance` | text | Plans and issues only: `pending-user` while in `Work/Review/`, `passed` once every gate clears. Omit otherwise. |
| `completed` | date | Plans and issues only: set when `status` becomes `done`. |
| `review_after` | date | Optional date trigger for a `flag/revisit` or `flag/delayed` note. No automatic reminder is implied. |
| `authority` | text | `required`, `advisory`, `evidence`, or `historical`. |
| `verified` | date | Last validation against live project evidence. Omit when never verified. |
| `source_commit` | text | Short commit used for validation. Omit when not applicable. |
| `updated` | date | Last meaningful edit to the note. |
| `context_keys` | list | Registry keys supplied by this note. |
| `aliases` | list | Previous names and useful acronyms. |
| `tags` | tags | Sparse cross-cutting workflow markers. |

Use nested tags only for cross-cutting queues: `work/plan`, `work/issue`, `status/blocked`, `status/needs-review`, `agent/context`, `history/change`, and the `flag/*` attention tags in `Note Flags`. Do not duplicate every folder and property as a tag.

## Acceptance Stage

A plan or issue enters review when its code is complete and source-verified, its related tests ran and passed, no known bug remains, and only user acceptance is left (in-game feel, visual or audio approval).

1. Move the note to `Work/Review/`, set `status: review` and `acceptance: pending-user`.
2. Add one line per open gate to [[Work/User Acceptance Queue]] under a heading for the note: `- [ ] [[Work/Review/<Note>]] — <what the user checks in game>`.
3. When the user confirms a gate, remove its line. When no lines remain, set `status: done`, `acceptance: passed`, `completed`, then move the note to `History/Completed Plans/` or `History/Closed Issues/` and write the implementation record.
4. A failed gate moves the note back to `Work/Plans/` or `Work/Issues/` (or opens a narrow issue that links it) and removes its queue lines.

- A failed related test, a known bug, or unimplemented scope (missing phase, asset or decision) keeps the note active; review is not a parking state for unfinished work.
- After any move, search for links to the old path and repair them; a move does not rewrite links automatically.

## Guidance Extraction

Before a plan or issue leaves `Work/`, extract reusable rules, known issues and verified solutions into the canonical `Knowledge/` note, then record the destination links in the plan. If nothing is reusable, record an explicit "no reusable guidance" reason. Verified results may be extracted from an active plan; unfinished work stays with its owner.

Record a known issue or solution under the owning note's `Edge Cases` heading as: symptom and scope → cause and confidence → workaround or fix → evidence → remaining verification → owning plan. Label proposals; only verified fixes become reusable solutions.

## Note Flags

Flags mark attention needs. They do not establish policy, change `status` or `acceptance`, authorize work, reopen history, or prove defects. Add them to the existing `tags` list and preserve unrelated metadata.

| Tag | Meaning | Required context and removal |
|---|---|---|
| `flag/important` | Durable, high-impact knowledge. | State the impact or regression it prevents; keep while useful. |
| `flag/revisit` | Review, revalidation or guidance extraction needed. | State the reason and next trigger; remove when resolved. |
| `flag/issue` | Unresolved concern, limitation or suspected defect. | State scope, evidence and next action; remove when resolved or disproved. |
| `flag/broken` | Confirmed failure under stated conditions. | State reproduction or evidence and any workaround; remove after the fix is verified. |
| `flag/delayed` | Work deliberately deferred. | State the reason and the resume date, dependency or decision; remove on resumption or cancellation. |

- Write one concise reason or action per active flag in the note body. Use `flag/broken` alone for one finding; combine `flag/issue` and `flag/broken` only for distinct findings.
- Discovery in Obsidian: search `tag:flag/revisit OR tag:flag/issue OR tag:flag/broken OR tag:flag/delayed` for action-needed notes.
- Discovery by agents: search note frontmatter for the literal tag (for example `flag/issue`), then read the returned note's actual `tags`. Text matches may be prose examples.

## Diagram Rules

- A diagram must answer one question. Split diagrams that mix ownership, runtime sequence, and implementation detail.
- Prefer top-to-bottom flow. Keep an inline Mermaid diagram to roughly 12 nodes or 15 relationships; use a table for larger relationship matrices.
- Quote labels containing parentheses or punctuation. Avoid reserved identifiers such as `Actor` in sequence diagrams.
- Put the explanation before the diagram so the note remains useful if rendering fails.
- Render-test changed Mermaid blocks. Do not solve clipping by changing `.obsidian` CSS or plugin configuration.

## Tooling Basis

The structure uses ordinary folders, Markdown links, YAML properties, nested tags, templates, and Obsidian Bases. It intentionally requires no community plugin.

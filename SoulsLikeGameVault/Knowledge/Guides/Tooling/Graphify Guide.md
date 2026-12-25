---
title: Graphify Guide
type: guide
domains:
  - tooling
status: current
authority: advisory
verified: 2026-12-15
updated: 2026-12-15
context_keys:
  - graphify
aliases:
  - GRAPHIFY_GUIDE
tags: []
---
# Graphify Guide

Graphify turns `Assets/Scripts` into a knowledge graph (`graphify-out/graph.json`) for orientation questions. Policy: root `AGENTS.md` → Code Navigation: Serena and Graphify. Ported from the Empire at War vault on 2026-12-15 with this checkout's versions and scope.

## Rules

- Graphify answers orientation, subsystem, impact and A→B path questions. Serena answers exact references, renames and edits.
- Confirm with Serena (`find_referencing_symbols`) before any edit or rename; the graph never proves a reference is absent.
- Query the existing graph; do not rebuild it unless the user asks for an update.
- `graphify-out/` is generated local state, git-ignored, and never authoritative documentation. Live source wins on any disagreement.

## Important Values

- Scope (`.graphifyignore`): `Assets/Scripts/**` minus `Assets/Scripts/Editor/**` and the generated `Services/Input/ProjectInputActions.cs`.
- Rebuilds: git hooks (`post-commit`, `post-checkout`, installed by `graphify hook install`) rebuild the code graph after each commit or branch switch. There is no watcher, so uncommitted edits are not in the graph.
- Current graph: built 2026-09-22 20:01, matching the last commit `4aceaa46`. Every uncommitted change since then is missing from it.
- Versions: CLI, hooks, skill and MCP all run `graphify` 0.9.125 (MCP pin `graphifyy[mcp]==0.9.125` since 2026-12-15).
- MCP tools available in 0.9.125: `query_graph`, `affected`, `get_node`, `get_section`, `get_neighbors`, `get_community`, `god_nodes`, `graph_stats`, `shortest_path`, `import_cycles`, plus PR tools. Codex enables only `query_graph`, `get_node`, `get_neighbors`, `god_nodes`, `graph_stats`, `shortest_path`.
- Size at the last build: 5,274 nodes, 10,527 edges, 307 communities.

## Edge Cases

- A long-running uncommitted branch makes the graph stale. Commit, or run a manual update only when the user asks.
- Graphify writes a dated backup folder per rebuild day in some versions; set `GRAPHIFY_NO_BACKUP=1` if `graphify-out/` grows.
- `uv tool upgrade graphifyy` fails with `Access is denied` while any `graphify-mcp` process runs; close agent sessions first.

## Files

- `.graphifyignore`, `graphify-out/graph.json`, `.git/hooks/post-commit`, `.git/hooks/post-checkout`.
- `.agents/skills/graphify/` — the Graphify skill.

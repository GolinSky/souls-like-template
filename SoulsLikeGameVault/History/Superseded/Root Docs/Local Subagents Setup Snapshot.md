---
title: Local Subagents Setup Snapshot
type: archive
domains:
  - tooling
status: superseded
authority: historical
updated: 2026-12-15
aliases:
  - LOCAL_SUBAGENTS_SETUP
tags: []
---

> [!note] Historical
> Moved into the vault on 2026-12-15 from: Untracked repository root `LOCAL_SUBAGENTS_SETUP.md`; live roles are `.codex/agents/*.toml`. Do not use it as current guidance.

# Local Subagents Setup

Snapshot of the local Codex subagent configuration for `F:\Private\SoulsLikeTemplate`.

Generated from:

- `.codex/config.toml`
- `.codex/agents/*.toml`
- `.codex/agents/README.md`
- `.agents/mcp_config.json`

The role tables below show effective MCP access as parent configuration plus each
role's explicit overrides. The live TOML files are authoritative when they differ
from the README.

## Global multi-agent defaults

Defined in `.codex/config.toml`:

| Setting | Value |
|---|---|
| Multi-agent feature | Enabled |
| Agents | Enabled |
| Maximum concurrent child threads per session | 4 |
| Default subagent model | `gpt-5.6-terra` |
| Default subagent reasoning effort | `high` |
| Interrupt message | Enabled |

Every current role explicitly sets its own model and reasoning effort, so the
global model is a fallback rather than the effective model for these roles.

## Subagent matrix

| Role | Model | Reasoning | Sandbox | Effective MCP servers |
|---|---|---:|---|---|
| `context_curator` | `gpt-5.6-luna` | low | read-only | `soulslike-vault`, `unity` |
| `csharp_worker` | `gpt-5.6-terra` | high | workspace-write | `serena`, `soulslike-vault`, `unity` |
| `graph_explorer` | `gpt-5.6-luna` | medium | read-only | `graphify` |
| `unity_architect` | `gpt-5.6-sol` | high | read-only | `serena`, `soulslike-vault`, `unity` |
| `unity_operator` | `gpt-5.6-terra` | medium | workspace-write | `soulslike-vault`, `unity` |
| `unity_profiler` | `gpt-5.6-terra` | high | read-only | `soulslike-vault`, `unity` |
| `unity_reviewer` | `gpt-5.6-terra` | high | read-only | `soulslike-vault`, `unity` |
| `unity_test_runner` | `gpt-5.6-luna` | low | read-only | `soulslike-vault`, `unity` |

`obsidian` is disabled globally and is not effective for any role. `graphify` is
disabled globally and is enabled only by `graph_explorer`.

## MCP server definitions

### `serena`

- Parent status: enabled.
- Transport: HTTP MCP at `http://127.0.0.1:9121/mcp`.
- Effective roles: `csharp_worker`, `unity_architect`.
- Explicitly disabled by: `context_curator`, `graph_explorer`, `unity_operator`,
  `unity_profiler`, `unity_reviewer`, and `unity_test_runner`.

### `soulslike-vault`

- Parent status: enabled by default; no `enabled = false` override in the parent.
- Transport: stdio through Node.js.
- Executable: `C:\Program Files\nodejs\node.exe`.
- Server package: `@bitbonsai/mcpvault` version `0.16.0`.
- Vault path: `F:\Private\SoulsLikeTemplate\SoulsLikeGameVault`.
- Effective roles: every role except `graph_explorer`.

### `unity`

- Parent status: enabled by default; no `enabled = false` override in the parent.
- Transport: Unity MCP command.
- Executable: `C:\Users\golin\AppData\Local\Unity\bin\unity.exe`.
- Arguments: `mcp --project-path F:\Private\SoulsLikeTemplate`.
- Effective roles: every role except `graph_explorer`.

### `graphify`

- Parent status: disabled.
- `graph_explorer` override: enabled.
- Transport: `uvx` running `graphify-mcp` from `graphifyy[mcp]==0.9.54`.
- Graph input: `graphify-out/graph.json`.
- Enabled tools: `query_graph`, `get_node`, `get_neighbors`, `god_nodes`,
  `graph_stats`, and `shortest_path`.
- Approval mode: `approve`.
- Environment: `GRAPHIFY_QUERY_LOG_DISABLE=1`.

### `obsidian`

- Parent status: disabled.
- URL: `http://127.0.0.1:27123/mcp/`.
- Authentication header exists in the parent file but is intentionally omitted
  here; the token is not reproduced in this report.
- No role enables it.

## Role-specific workflow routing

These are the required project skills stated by each role configuration and the
repository instructions:

| Role | Required workflow | Conditional workflow(s) |
|---|---|---|
| `context_curator` | `$soulslike-context` | — |
| `csharp_worker` | `$soulslike-csharp-change` | `$soulslike-context`, `$soulslike-ui-workflow`, `$soulslike-animation-workflow` |
| `graph_explorer` | `$graphify`, `$soulslike-code-navigation` | `$soulslike-context` when assigned a registered context key |
| `unity_architect` | `$soulslike-unity-architecture` | `$soulslike-context`, `$soulslike-ui-workflow` |
| `unity_operator` | `$soulslike-unity-assets` | `$soulslike-context`, `$soulslike-ui-workflow`, `$soulslike-animation-workflow` |
| `unity_profiler` | `$soulslike-performance-analysis` | `$soulslike-context` when assigned a registered context key |
| `unity_reviewer` | `$soulslike-change-review` | Same applicable domain skill as the reviewed change |
| `unity_test_runner` | `$soulslike-validation` | Same applicable domain skill as the validation target |

## Important configuration notes

- All role-local `[agents]` sections set `enabled = false`, preventing recursive
  subagent creation.
- Only `csharp_worker` and `unity_operator` have `workspace-write` sandboxes;
  the other roles are read-only.
- The project README says Serena is inherited by `unity_reviewer`, but the live
  `.codex/agents/unity-reviewer.toml` explicitly sets Serena to disabled. This
  report follows the live TOML.
- `.agents/mcp_config.json` separately declares only `soulslike-vault` and
  `unity`; it contains no model or role definitions.


---
title: MCP Setup
type: guide
domains:
  - tooling
status: current
authority: advisory
verified: 2026-12-15
updated: 2026-12-15
context_keys:
  - mcp-setup
aliases:
  - MCP servers
tags:
  - flag/issue
---
# MCP Setup

Which local MCP servers agents use in this checkout, and which file each client reads. `.codex/config.toml` is canonical (root `AGENTS.md` → Authority and Configuration Ownership); the other files mirror it. Obsidian configuration, credentials and ports are protected (root `AGENTS.md` → Obsidian Configuration Protection): this note documents them and changes nothing.

## Servers

| Server | Runs as | Purpose | Notes |
|---|---|---|---|
| `unity` | `unity mcp --project-path <repo>` | Editor automation through `com.unity.pipeline` 1.1.0 | Reference: [[Knowledge/Guides/Tooling/Unity Pipeline CLI]]. Legacy Coplay `mcp-for-unity` is banned. |
| `serena` | HTTP `http://127.0.0.1:9121/mcp` | C# symbols, references, renames, symbol edits | One backend per checkout; Empire at War uses `:9122`. Setup: `Tools/Serena/README.md`, [[Knowledge/Guides/Tooling/Serena MCP Setup - Windows and macOS]]. |
| `soulslike-vault` | `node` + `@bitbonsai/mcpvault` 0.16.0 (per-user install under `%LOCALAPPDATA%\AI-Tools\mcpvault`) over stdio | Read and write vault notes | Preferred vault reader ([[Meta/Agent Context Registry]] → Registry Rules). |
| `graphify` | `uvx --from graphifyy[mcp]==0.9.125 graphify-mcp graphify-out/graph.json` | Read-only architecture graph queries | Disabled in Codex (parent); enabled for the `graph_explorer` role. See [[Knowledge/Guides/Tooling/Graphify Guide]]. |
| `blender` | `uvx mcp-for-blender==2.1.3`, safe mode, telemetry off, `127.0.0.1:9876` | Blender scene work | Needs the Blender add-on running. |
| `obsidian` | HTTP `127.0.0.1:27123` | Retired REST bridge | `enabled = false` in Codex; not mirrored elsewhere. Do not re-enable. |

Penpot MCP is configured per user (global Codex config), not in this repository (root `AGENTS.md` → Penpot AI Kit).

## Client Files

| Client | File | Servers |
|---|---|---|
| Codex | `.codex/config.toml` (canonical) | all of the above; `graphify` and `obsidian` disabled |
| Claude Code | `.mcp.json` | `unity`, `serena`, `soulslike-vault`, `graphify`, `blender` |
| Antigravity / agents | `.agents/mcp_config.json` | `soulslike-vault`, `unity` |
| Gemini CLI | `GEMINI.md` (policy only; no MCP mirror) | — |

- `.mcp.json` uses relative paths (`.`, `SoulsLikeGameVault`, `graphify-out/graph.json`) so Claude Code resolves them from the repository root. Claude Code asks once to approve project servers.
- After changing `.codex/config.toml`, update every mirror in the same change. The `graphify` pin lives in three files: `.codex/config.toml`, `.codex/agents/graph-explorer.toml` and `.mcp.json`.
- 2026-12-15: `graphify` pin raised from 0.9.54 to 0.9.125 in all three files to match the installed CLI and skill; a stdio session answered `graph_stats`, `query_graph` and `get_node`.

## Edge Cases

Open issues (`flag/issue`), reported and not changed here:

- `.codex/config.toml` stores the retired `obsidian` server's bearer token in plain text, and the file is tracked by git. Removing or rotating it is an Obsidian configuration change and needs an explicit user request.
- Two Unity Editors on one machine both defaulted to port `7800`; always pass `--project-path` so the CLI and `unity mcp` reach this project's Editor.

## Files

- `.codex/config.toml`, `.mcp.json`, `.agents/mcp_config.json`, `CLAUDE.md`, `GEMINI.md`.
- `Tools/Serena/` — Serena service scripts.

# Claude Code Instructions

Repository-wide agent policy lives in `AGENTS.md`. Read and follow it before any work.

@AGENTS.md

Run only the tests created, changed or related to the current work. Follow `Test Execution` and `Unity Test Safety` in `AGENTS.md`; never run the full suite unless the user asks.

Claude-specific MCP servers are mirrored from `.codex/config.toml` in `.mcp.json`. The retired `obsidian` REST bridge is not mirrored; use `soulslike-vault`.

Follow `Code Navigation: Serena and Graphify` in `AGENTS.md` for every `.cs` change: Serena tools are `mcp__serena__*`; do not use ad-hoc Bash `sed`/heredoc rewrites on `.cs` files even where auto mode allows them. Claude Code keeps Serena's tool list from session start: tools Serena added later appear only in a new session; use `Tools/Serena/Stop-Serena.ps1` + `Start-Serena.ps1` meanwhile.

`.codex/agents/*.toml` roles are Codex-only. In Claude Code, map them to the Agent tool with the same narrow briefs and the skills named in `AGENTS.md` → `Project skill routing`.

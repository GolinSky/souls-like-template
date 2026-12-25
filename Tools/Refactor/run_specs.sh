#!/usr/bin/env bash
# Usage: Tools/Refactor/run_specs.sh <spec>...
# Per spec: move -> compile in Unity batch mode -> commit. Stops on the first error. The Editor must be closed.
# The first line of a spec ("# <text>") becomes the commit message.
set -euo pipefail
cd "$(dirname "$0")/../.."
version=$(sed -n 's/^m_EditorVersion: //p' ProjectSettings/ProjectVersion.txt | tr -d '\r')
unity="${UNITY_EDITOR:-F:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe}"
[ -z "$(git status --porcelain)" ] || { echo "Working tree is not clean."; exit 1; }
mkdir -p Logs
for spec in "$@"; do
  python Tools/Refactor/feature_move.py "$spec"
  if ! "$unity" -batchmode -quit -projectPath "$PWD" -logFile Logs/refactor-compile.log; then
    echo "COMPILE FAILED: $spec"
    grep -E "error CS" Logs/refactor-compile.log | sort -u | head -30 || true
    exit 1
  fi
  git add -A
  git commit -q -m "$(head -1 "$spec" | sed 's/^# *//')"
  git log -1 --format='%h %s'
done

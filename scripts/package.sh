#!/usr/bin/env bash
# Build a clean release zip of the mod from a git ref (default: HEAD).
# Excluded paths are configured in .gitattributes (export-ignore).
# Usage: scripts/package.sh [ref] [output.zip]
set -euo pipefail
cd "$(dirname "$0")/.."
ref="${1:-HEAD}"
out="${2:-TraderGen-$(git describe --tags --always "$ref").zip}"
git archive --format=zip --prefix=TraderGen/ --worktree-attributes -o "$out" "$ref"
echo "$out ($(du -h "$out" | cut -f1))"

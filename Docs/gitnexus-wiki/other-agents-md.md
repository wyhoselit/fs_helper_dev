# Other — AGENTS.md

# AGENTS.md — GitNexus Code Intelligence Protocol

## Purpose

AGENTS.md sets strict workflow for code changes in repos indexed by GitNexus. Enforces impact analysis, change detection, and safe navigation. Prevents accidental breakage, silent risk, and untracked refactors. Central doc for all contributors.

## How It Works

- All edits to functions, classes, methods require pre-change impact analysis.
- All commits require change detection to verify scope.
- High/critical risk changes must be surfaced to user before proceeding.
- Symbol renames/refactors must use GitNexus-aware tools, not dumb search/replace.
- Provides resource links for codebase context, process tracing, and skill docs.
- Integrates with OpenWiki for living documentation.

## Key Components

### Mandatory Workflows

- **Impact Analysis:**  
  Run `impact({target: "symbolName", direction: "upstream"})` before editing any symbol. Report blast radius.
- **Change Detection:**  
  Run `detect_changes()` before commit. For regression, compare with default branch.
- **Risk Warnings:**  
  If impact analysis returns HIGH or CRITICAL, warn user before edit.
- **Safe Refactoring:**  
  Use `rename` for symbol changes. Never use find-and-replace.
- **Exploration:**  
  Use `query` and `context` for code search and symbol context.

### Prohibited Actions

- Never edit symbols without impact analysis.
- Never ignore HIGH/CRITICAL risk warnings.
- Never rename with find-and-replace.
- Never commit without running `detect_changes()`.

### Resources Table

Quick links to codebase context, clusters, processes, and execution traces via GitNexus URLs.

### CLI Skill Files

Maps common tasks to skill docs for architecture, impact, debugging, refactoring, and CLI usage.

### OpenWiki Integration

- Documents codebase via OpenWiki.
- Scheduled workflow keeps wiki fresh.
- Manual edits to generated wiki pages discouraged.

## Connections to Codebase

- No direct code calls or execution flows.
- Enforces process discipline for all code changes.
- All contributors must follow AGENTS.md before touching code.
- GitNexus tools referenced throughout for analysis, refactor, and review.

## Diagram — Workflow Overview

```mermaid
flowchart TD
    A[Edit Symbol] --> B{Run impact}
    B -- HIGH_CRITICAL["HIGH/CRITICAL"] --> C[Warn User]
    B -- LOW_MEDIUM["LOW/MEDIUM"] --> D[Proceed]
    D --> E[Make Change]
    E --> F[Run detect_changes]
    F -- Unexpected Scope --> G[Abort/Review]
    F -- Expected Scope --> H[Commit]
```

## Summary

AGENTS.md is gatekeeper. All code changes pass through impact analysis and change detection. No shortcuts. Use GitNexus tools for all navigation, refactor, and review. OpenWiki keeps docs current. Follow or break codebase.
# Other — CLAUDE.md

# CLAUDE.md — GitNexus Configuration & Developer Guidance

## Purpose

CLAUDE.md serves as project-level configuration and developer guidance for GitNexus code intelligence integration. It establishes indexing parameters, defines mandatory development workflows, and provides reference links to GitNexus skill files for common tasks.

## How It Works

### GitNexus Indexing

Project indexed as **fs_helper_dev** with:
- 76,896 symbols
- 94,748 relationships  
- 300 execution flows

Index refresh: `node .gitnexus/run.cjs analyze` from project root

### Mandatory Development Workflow

1. **Impact Analysis** — Before editing any function/class/method:
   ```bash
   impact({target: "symbolName", direction: "upstream"})
   ```
   Report blast radius to user.

2. **Change Detection** — Before committing:
   ```bash
   detect_changes()
   ```
   Verify changes only affect expected symbols.

3. **Regression Review** — Compare against base branch:
   ```bash
   detect_changes({scope: "compare", base_ref: "2017-Elastic"})
   ```

4. **Security Review** — For security analysis:
   ```bash
   explain({target: "fileOrSymbol"})
   ```

### Exploration Tools

- **Find execution flows**: `query({search_query: "concept"})`
- **Symbol context**: `context({name: "symbolName"})`

## Key Components

### GitNexus Resources

| Resource | Purpose |
|----------|---------|
| `gitnexus://repo/fs_helper_dev/context` | Codebase overview, index freshness |
| `gitnexus://repo/fs_helper_dev/clusters` | All functional areas |
| `gitnexus://repo/fs_helper_dev/processes` | All execution flows |
| `gitnexus://repo/fs_helper_dev/process/{name}` | Step-by-step execution trace |

### CLI Skill References

| Task | Skill File |
|------|------------|
| Architecture exploration | `.claude/skills/gitnexus/gitnexus-exploring/SKILL.md` |
| Impact analysis | `.claude/skills/gitnexus/gitnexus-impact-analysis/SKILL.md` |
| Bug tracing | `.claude/skills/gitnexus/gitnexus-debugging/SKILL.md` |
| Refactoring | `.claude/skills/gitnexus/gitnexus-refactoring/SKILL.md` |
| Tools reference | `.claude/skills/gitnexus/gitnexus-guide/SKILL.md` |
| Index management | `.claude/skills/gitnexus/gitnexus-cli/SKILL.md` |

### OpenWiki Integration

Repository uses OpenWiki for recurring documentation. Workflow:
1. Start with `openwiki/quickstart.md`
2. Follow links to architecture, workflows, domain concepts
3. GitHub Actions auto-refreshes wiki
4. Hand-edit only when explicitly asked

## Architecture Diagram

```mermaid
graph TD
    A[CLAUDE.md] --> B[GitNexus Index]
    A --> C[Development Rules]
    A --> D[Skill File References]
    B --> E[Symbol Analysis]
    C --> F[Impact Analysis]
    C --> G[Change Detection]
    D --> H[CLI Skills]
    H --> I[Exploring]
    H --> J[Impact Analysis]
    H --> K[Debugging]
    H --> L[Refactoring]
```

## Connections to Codebase

This module acts as a gateway to the broader codebase:

- **Index freshness** determines reliability of all GitNexus queries
- **Skill files** provide detailed workflows for code navigation
- **OpenWiki** maintains living documentation of architecture and concepts
- **Impact analysis** prevents breaking changes across symbol boundaries

## Critical Rules

### MUST DO
- Run impact analysis before any symbol modification
- Run `detect_changes()` before committing
- Warn user on HIGH/CRITICAL risk warnings
- Use `query()` for concept exploration
- Use `context()` for symbol details
- Use `explain()` for security review

### NEVER DO
- Edit symbols without impact analysis
- Ignore HIGH/CRITICAL risk warnings
- Rename symbols with find-and-replace
- Commit without change detection

## Error Recovery

If `.gitnexus/run.cjs` missing:
```bash
npx gitnexus analyze
```

If npm 11 crash:
```bash
npm i -g gitnexus
```

Reference issue #1939 for known problems.
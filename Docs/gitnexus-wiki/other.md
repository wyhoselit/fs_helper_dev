# Other

# Other Module Group

## Purpose
Central repository for static documentation, project metadata, deployment tooling, and configuration artifacts. Provides context for the `Foreshow` and `FsWebApp` ecosystems without runtime code execution.

## Sub-module Organization

### Documentation & Knowledge
*   [AGENTS.md](AGENTS.md) & [CLAUDE.md](CLAUDE.md): Define GitNexus indexing, impact analysis, and development workflows.
*   [OpenWiki](openwiki.md): Repository-wide knowledge base and navigation.
*   [Readme](Readme.md): Static project context.
*   [changelog.txt](changelog.txt) & [createChangelog.cmd](createChangelog.cmd): Historical release tracking and automation.

### Deployment & Configuration
*   [Release.Packages](Release.Packages-FsLibs.md): Centralized `log4net` configurations and assembly redirects for `FSHelper` libraries.
*   [FsWebProvider](Release.Packages-FsWebProvider-current.md): Installation and service management scripts for `StatusEnterprise` integration.

### Data Schemas & Models
*   [FSWebApp.Releases](FSWebApp.Releases-FsWebApp.md): OPC UA XML schemas defining dashboard visualization contracts (TopView, TopNAnalysis).

### Career & Portfolio
*   [Career Modules](career-summary.md): Automated resume generation and project-specific metadata for ATS optimization.

## Workflow Integration
The module group acts as the "glue" for the development lifecycle:
1. **Development**: `AGENTS.md` and `CLAUDE.md` enforce safety and indexing standards.
2. **Deployment**: `FsWebProvider` scripts automate the transition of `FsWebApp` components into production environments.
3. **Maintenance**: `createChangelog.cmd` and `OpenWiki` maintain project history and technical documentation.
4. **Visualization**: `FSWebApp.Releases` schemas ensure consistent data contracts between backend telemetry and frontend dashboard components.

```mermaid
graph TD
    Docs[Knowledge/Wiki] --> Dev[Workflow/Agents]
    Dev --> Deploy[Deployment/Install]
    Deploy --> Schema[Data Schemas/OPC UA]
    Schema --> Dashboard[FsWebApp Dashboard]
```
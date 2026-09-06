# openwiki

# openwiki Documentation Module

## Purpose
Documentation repository for **Foreshow Helper & FsWebApp** platform. Provides structured, resume-ready technical documentation covering architecture, modules, and execution flows. Target audience: recruiters, new contributors, platform operators.

## Structure

```
openwiki/
├── INSTRUCTIONS.md          # Authoring guidelines (resume-oriented)
├── index.md                 # Root navigation
├── quickstart.md            # Project overview + 5-min run guide
├── architecture/
│   ├── index.md             # Architecture doc index
│   └── overview.md          # System tiers + sequence diagram
└── modules/
    ├── index.md             # Module doc index
    ├── connectors-storage.md   # SCOM/Nagios + SQLite/EF6
    ├── dashboard-service.md    # NancyFx + Topshelf + plugins
    ├── event-tracking.md       # FET async ingestion pipeline
    └── xmpp-stack.md           # Sharp.Xmpp + 15 XEPs
```

## Key Characteristics

- **Source-grounded**: All docs reference actual file paths (`/FsWebApp/Connector/`, `/Foreshow.Helper/Opensources/Sharp.Xmpp/`)
- **Mermaid diagrams**: Architecture tiers, connector data flow, XMPP SI transfer sequence
- **Cross-linked**: Modules reference each other + architecture overview
- **Resume-ready**: Quickstart highlights quantified achievements (100k+ lines/min, 15+ XEPs, sub-ms dashboard queries)

## Authoring Rules (from INSTRUCTIONS.md)

1. One-line project positioning + problem solved (3-second scan)
2. Core highlights with quantified results
3. Tech stack + architectural decisions (why these technologies)
4. System architecture with Mermaid
5. 5-minute quick start
6. Resume-ready bullet points

Style: concise, professional, data-driven, no implementation noise.

## Integration with Codebase

| Doc File | Primary Code References |
|----------|------------------------|
| `architecture/overview.md` | `Foreshow.Helper`, `FsWebApp`, `FsWeb.Repository` |
| `modules/connectors-storage.md` | `/FsWebApp/Connector/FSHelper.SCOM/`, `/FsWebApp/Connector/FSHelper.Nagios/`, `/FsWebApp/DataLayer/FsWeb.Repository/` |
| `modules/dashboard-service.md` | `/FsWebApp/WebApp/FsWeb.WebApp/`, `/FsWebApp/Modules/FsWeb.WebApp.Modules/` |
| `modules/event-tracking.md` | `/Foreshow.Helper/FSHelper.FET/Foreshow.Helper.FET/` |
| `modules/xmpp-stack.md` | `/Foreshow.Helper/Opensources/Sharp.Xmpp/` |

## Maintenance

- Update when: new modules added, architecture shifts, XEP support changes, connector patterns evolve
- Validate: file paths in docs match actual repo structure
- Keep diagrams ≤10 nodes for readability

## Quick Reference

```mermaid
graph TD
    Quickstart[quickstart.md] --> Arch[architecture/overview.md]
    Quickstart --> Mods[modules/index.md]
    Arch --> XMPP[modules/xmpp-stack.md]
    Arch --> FET[modules/event-tracking.md]
    Arch --> Conn[modules/connectors-storage.md]
    Arch --> Dash[modules/dashboard-service.md]
    Conn --> Dash
    FET --> Dash
    XMPP --> FET
```
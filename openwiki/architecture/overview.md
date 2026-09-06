---
type: Architecture Overview
title: System Architecture & Execution Flows
description: High-level architectural overview of Foreshow.Helper, FsWebApp, and connector subsystems, illustrating component cohesion and end-to-end data flows.
resource: /ARCHITECTURE.md
tags: [architecture, design, data-flow, execution-flow]
---

# System Architecture & Execution Flows

The platform is structured into three primary tiers: **Communication & Telemetry (`Foreshow.Helper`)**, **Storage & External Connectors (`Foreshow.Connector` & `FsWeb.Repository`)**, and **Application & Presentation (`FsWebApp`)**.

## Architectural Tiers

1. **Presentation & Application Tier (`FsWebApp`)**:
   - Built on NancyFx running inside a Topshelf host.
   - Dynamic plugin architecture via `NancyModuleHelper.GetModulesFromPlugins()`.
   - Directly surfaces monitoring views by communicating with the dashboard repository. Detailed in [Dashboard & Web Modules](../modules/dashboard-service.md).

2. **Telemetry & Messaging Tier (`Foreshow.Helper`)**:
   - Contains the core [XMPP Communication Stack](../modules/xmpp-stack.md) (`Sharp.Xmpp`).
   - Hosts the [Event Tracking & Telemetry (FET)](../modules/event-tracking.md) pipeline for asynchronous socket log ingestion.

3. **Connector & Persistence Tier**:
   - Integrates monitoring agents (SCOM and Nagios).
   - Manages SQLite persistence and in-memory caches. Explored in [Connectors & Storage](../modules/connectors-storage.md).

## Key Cross-Community Execution Flows

```mermaid
sequenceDiagram
    participant Ext as External IT (SCOM/Nagios/Logs)
    participant Conn as Connectors / Ingestion
    participant Store as SQLite / Memory Cache
    participant Repo as FsDashboardRepository
    participant Web as NancyFx API / Web UI

    Ext->>Conn: Push / Query telemetry & alerts
    Conn->>Store: Ingest & Cache snapshot (EF6)
    Web->>Repo: Request Dashboard Metrics (e.g. GetHealthState)
    Repo->>Store: Query cached entities
    Store-->>Repo: Return views
    Repo-->>Web: Formatted JSON / ViewModels
```

### Critical Flow Traces
- **XMPP SI File Transfer**: Flows from `OnStreamInitiationRequest` through `FeatureNegotiation` and `DataFormFactory` to XML generation via `DataField.ToXmlElement()`.
- **Dashboard Telemetry Aggregation**: Incoming HTTP calls on `FsDashboardModule` dispatch to `FsDashboardRepository`, which queries local SQLite caches populated by periodic connector jobs.

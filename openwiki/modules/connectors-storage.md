---
type: Module Documentation
title: Connectors & Persistence Architecture
description: Comprehensive overview of external monitoring system connectors (SCOM, Nagios) and local data persistence mechanisms (SQLite, AmbientDbContextLocator).
tags: [connectors, scom, nagios, sqlite, persistence, entity-framework]
---

# Connectors & Persistence Architecture

## Overview
The platform aggregates operational data across disparate enterprise infrastructure systems. To achieve high availability and fast dashboard load times, it employs a **hybrid connector architecture**: external monitoring data is periodically ingested, normalized, and cached in a local SQLite database using Entity Framework 6.

**Location**: `/FsWebApp/Connector/` and `/FsWebApp/DataLayer/`

## Monitoring Connectors

### 1. Microsoft SCOM Connector (`FSHelper.SCOM`)
- **Integration Mode**: Direct SQL queries against the Operations Manager database (`OperationsManager`) with fallback to SCOM SDK interop.
- **Key Models**: `ScomDbAlertView`, `ScomDbPerformanceView`, `ScomDbHealthStateView`.
- **Functionality**:
  - Monitors high-severity alerts.
  - Queries server health states (`HealthStateRepository.cs`).
  - Fetches OS/Application performance counters.

### 2. Nagios Connector (`FSHelper.Nagios`)
- **Integration Mode**: Direct database access to Nagios NDOUtils / MySQL schema (`NagiosDbContext`).
- **Key Models**: `NagiosHostStateView`, `NagiosServiceStateView`.
- **Functionality**:
  - Pulls host status and service check outcomes (`nagios_hoststatus`, `nagios_servicestatus`).
  - Formats states into a unified status enum compatible with the dashboard.

## Persistence & Caching Layer

```mermaid
graph LR
    subgraph External Sources
        SCOM[SCOM SQL DB]
        Nagios[Nagios MySQL DB]
    end

    subgraph Connector Repositories
        ScomRepo[ScomRepository]
        NagiosRepo[NagiosRepository]
    end

    subgraph Local Storage
        SQLite[(SQLite Cache DB)]
        MemCache[In-Memory Cache]
    end

    subgraph Presentation
        DashboardRepo[FsDashboardRepository]
    end

    SCOM --> ScomRepo
    Nagios --> NagiosRepo
    ScomRepo --> SQLite
    NagiosRepo --> SQLite
    SQLite --> MemCache
    MemCache --> DashboardRepo
```

### 1. Local SQLite Caching
- **Implementation**: EF6 + `System.Data.SQLite` (`WebAppDbContext.cs`).
- **Resilience**: If SCOM or Nagios databases are unreachable due to network partition, the dashboard falls back to the latest snapshot in the SQLite cache.
- **Snapshot Sync**: Background jobs invoke methods like `SaveScomHealthStateListSqlite` to sync delta updates.

### 2. Context Management (`AmbientDbContextLocator`)
The persistence layer uses the `AmbientDbContextLocator` and `DbContextScope` pattern to manage Unit of Work transactions across repositories without tight coupling to specific `DbContext` instances.

## Key Repository Files
- **SCOM Repository**: `/FsWebApp/Connector/FSHelper.SCOM/FSHelper.Scom.Repository/ScomRepository.cs`
- **Nagios Repository**: `/FsWebApp/Connector/FSHelper.Nagios/FSHelper.Nagios.Repository/NagiosRepository.cs`
- **Dashboard Broker**: `/FsWebApp/DataLayer/FsWeb.Repository/FsDashboardRepository.cs`
- **SQLite Context**: `/FsWebApp/DataLayer/FsWeb.Repository/WebAppDbContext.cs`

## Related Modules
- [Dashboard & Web Modules](dashboard-service.md) — Serves cached connector data via NancyFx APIs.
- [System Architecture](../architecture/overview.md) — Illustrates end-to-end data flow between tiers.

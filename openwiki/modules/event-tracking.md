---
type: Module Documentation
title: Foreshow Event Tracking (FET)
description: High-throughput asynchronous telemetry ingestion and network socket analytics. Covers RawAsyncEngine, CSV mapping, FetSocketTrap, FetSocketCount, and traffic log analysis.
tags: [fet, telemetry, async, log-ingestion, network-analytics]
---

# Foreshow Event Tracking (FET) Module

## Overview
`FSHelper.FET` is a high-performance, non-blocking log ingestion and analytics pipeline for network socket telemetry. It processes raw flat-file/CSV log dumps from network equipment in real time, mapping them to strongly-typed domain models for alerting, trend analysis, and dashboard visualization.

**Location**: `/Foreshow.Helper/FSHelper.FET/Foreshow.Helper.FET/`

## Core Ingestion Pipeline

```
Raw Log Files (CSV/Flat)
       │
       ▼
RawAsyncEngine / TrafficEngine (Non-blocking async readers)
       │
       ▼
csvMapping.cs & *CsvMapping.cs  (Line → Model projection)
       │
       ▼
Domain Models:
  • FetSocketTrap      (trap events, severity, timestamps)
  • FetSocketCount     (socket counters, connection stats)
  • Traffic            (bandwidth, packet flow metrics)
       │
       ▼
In-Memory Aggregation & Filtering
  • *Filter.cs          (predicate-based slice)
  • *GroupView.cs       (rollup by type/host/time)
```

## Key Components

### 1. Async Ingestion Engines
- **`RawAsyncEngine`**: Base async log streamer. Uses `FileSystemWatcher` + `StreamReader` for tail-like behavior without blocking.
- **`TrafficEngine`**: Specialized for traffic log format; manages concurrent parsing of high-volume traffic feeds.

### 2. CSV Mapping Layer
`csvMapping.cs` and derived mappers (`FetSocketTrapCsvMapping.cs`, `FetSocketCountCsvMapping.cs`) define column-to-property bindings with type coercion, error tolerance, and timestamp normalization.

### 3. Repository Interfaces & Implementations
| Interface | Implementation | Purpose |
|-----------|----------------|---------|
| `ILogStatusRepository` | `LogStatusRepository.cs` | Query filtered log nodes & type-group rollups |
| `IFetSocketTrapRepository` | `FetSocketTrapRepository.cs` | Trap event storage & retrieval |
| `IFetSocketCountRepository` | `FetSocketCountRepository.cs` | Socket counter persistence & queries |

**Example**: `LogStatusRepository.GetTypeGroup(filter)` returns grouped counts by `LogType` with distinct hostnames for dashboard widgets.

### 4. Domain Models (Selected)
- **`FetSocketTrap`**: `{ TrapId, HostName, LogType, Severity, Timestamp, Message }`
- **`FetSocketCount`**: `{ HostName, SocketId, ConnectCount, DisconnectCount, ErrorCount, WindowStart, WindowEnd }`
- **`Traffic`**: `{ HostName, Interface, InBytes, OutBytes, InPackets, OutPackets, Timestamp }`

### 5. Filtering & Grouping
- **`LogStatusFilter`**, **`FetSocketTrapFilter`**, **`TrafficFilter`**: Fluent predicate builders for time windows, severity thresholds, host matching.
- **`LogStatusGroupView`**, **`TrapGroupView`**, **`TrafficGroupView`**: Pre-computed rollups consumed directly by NancyFx API endpoints.

## Data Flow to Dashboard
FET repositories are injected into `FsDashboardRepository` via the dashboard's dependency container. Dashboard queries (e.g., `GetTopTraffic`, `GetTrapSummary`) delegate to FET in-memory caches, providing sub-millisecond response times.

```csharp
// In FsDashboardRepository.cs
public TopNAnalysisView GetTopTraffic(int topN) {
    var traffic = _fetTrafficRepo.GetAllTraffic(new TrafficFilter { Top = topN });
    return traffic.ToTopNView();
}
```

## Performance Characteristics
- **Throughput**: Designed for 100k+ log lines/minute per engine instance.
- **Latency**: Async pipeline achieves <5ms end-to-end from file write to queryable model.
- **Memory**: Rolling in-memory windows (configurable TTL) with SQLite spillover for historical queries.

## Related Modules
- [Dashboard & Web Modules](../modules/dashboard-service.md) — Consumes FET repositories via `FsDashboardRepository`.
- [Connectors & Storage](../modules/connectors-storage.md) — SQLite cache layer for FET historical data persistence.
- [XMPP Stack](../modules/xmpp-stack.md) — Custom IQ extension can push FET alerts in real-time to XMPP subscribers.

## References
- Source: `/Foreshow.Helper/FSHelper.FET/Foreshow.Helper.FET/`
- Tests: `/Foreshow.Helper/Foreshow.Helpers.FET.Tests/`
- Architecture flows: [ARCHITECTURE.md](../ARCHITECTURE.md#functional-areas) (Modules: `Foreshow.Helper.FET`, `FET.TrafficLog.Tests`, `FET.LogStatus.Tests`)
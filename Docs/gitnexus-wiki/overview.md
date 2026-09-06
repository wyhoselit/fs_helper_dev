# fs_helper_dev — Wiki

# Foreshow Helper & FsWebApp

Enterprise infrastructure monitoring, real-time messaging, operations dashboard platform.

System ingests high-throughput telemetry, connects external monitoring systems (SCOM, Nagios, NetIQ), handles real-time protocol delivery via XMPP, serves web dashboard.

## Tech Stack

* Runtime: .NET Framework 4.5+
* Web host: NancyFx (Self-hosted via Topshelf)
* Persistence: Entity Framework 6, SQLite
* Protocol: Sharp.Xmpp (RFC 6120/6121, custom IQ, XEP extensions)

## High-Level Architecture

```mermaid
graph TD
    ExtDB[(SCOM / NetIQ DBs)] --> FC[Foreshow.Connector]
    FC --> DL[FsWebApp DataLayer]
    FH[Foreshow.Helper Core / FET] --> DL
    FH --> Comm[Sharp.Xmpp Comm]
    DL --> Host[FsWebApp Host]
    Host --> UI[Dashboard & Tenant Plugins]
    RP[Release.Packages] -. packages .-> Host
```

## Core Modules

* [Foreshow.Helper](foreshow-helper.md): Ingests log and socket streams via high-throughput FET engine (`RawAsyncEngine`). Provides domain entities, SQLite repositories, and full XMPP client implementation with XEP extensions (XEP-0004 Data Forms, XEP-0096 File Transfer, XEP-0060 PubSub).
* [FsWebApp](fswebapp.md): NancyFx host service. Aggregates metrics through central DataLayer, formats alert payloads, exposes endpoints for core dashboard and tenant plugins (Fpg, Twm, TstarTel).
* [Foreshow.Connector](foreshow-connector.md): Data extraction layer. Maps SCOM database entities via EF6 Code-First models and queries NetIQ AppManager tables via cached SQL recordsets.
* [Release.Packages](release-packages.md): Deployment targets, build assemblies, installer configurations.
* [Maintenance](maintenance.md): Automation scripts for git history extraction and changelog generation.

## Primary Execution Flows

### 1. Telemetry Ingestion & Real-Time Distribution
Raw event streams enter [Foreshow.Helper](foreshow-helper.md) FET pipeline. Normalizer parses CSV payloads, writes state to SQLite repository, routes updates through `Sharp.Xmpp` custom IQ extensions and stream handlers (`OnStreamInitiationRequest`).

### 2. Monitoring Metric Aggregation
[Foreshow.Connector](foreshow-connector.md) queries SCOM and NetIQ databases. [FsWebApp](fswebapp.md) DataLayer normalizes external records into internal status models. NancyFx modules bind data to dashboard views.

## Getting Started

Open solutions in Visual Studio (requires .NET Framework 4.5.2+ developer pack):

1. Primary library and backend engine: `Foreshow.Helper.sln`
2. Web monitoring dashboard: `FsWebApp.ELK.sln`

Build targets generate release binaries consumed by [Release.Packages](release-packages.md). Run Topshelf executable directly or install as Windows Service via `FsWebApp.exe install`. Run `createChangelog.cmd` in [Maintenance](maintenance.md) to generate release log from git history.
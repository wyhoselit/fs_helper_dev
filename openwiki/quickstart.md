---
type: Project Overview
title: Foreshow Helper & FsWebApp Knowledge Base
description: Unified .NET infrastructure and operations dashboard codebase combining real-time XMPP communication, high-throughput event tracking (FET), multi-source IT monitoring (SCOM/Nagios), and a self-hosted web dashboard.
tags: [quickstart, overview, dotnet, xmpp, monitoring, dashboard]
---

# Foreshow Helper & FsWebApp Overview

`fs_helper_dev` is an enterprise-grade .NET monitoring, communication, and operations platform. It unifies real-time messaging, asynchronous telemetry log ingestion, external system connectors, and an embedded self-hosted dashboard service.

## Core Highlights & Highlights for Resume
- **Real-Time Protocol Implementation**: Full-featured C# XMPP client (`Sharp.Xmpp`) supporting core RFCs and 15+ XEP extensions (e.g. XEP-0004 Data Forms, XEP-0096 SI File Transfer, XEP-0060 PubSub) with custom IQ extension routing.
- **High-Throughput Telemetry Ingestion (FET)**: High-speed asynchronous log streaming (`RawAsyncEngine`) and CSV mapping for network socket metrics (`FetSocketTrap`, `FetSocketCount`), enabling real-time network traffic analysis.
- **Micro-Web Architecture**: Self-hosted Windows Service architecture using **Topshelf** and lightweight HTTP framework **NancyFx**, supporting hot-pluggable UI/API modules.
- **Hybrid Multi-Source Monitoring**: Unified abstraction across disparate IT management systems (Microsoft SCOM and Nagios/NDOUtils) with local SQLite caching for offline resilience and fast querying.

## System Components

```mermaid
graph TD
    subgraph UI & API
        Dashboard["FsWebApp (NancyFx + Topshelf)"]
    end
    subgraph Data & Messaging
        Xmpp["Sharp.Xmpp (XEP Suite)"]
        FET["Foreshow Event Tracking (FET)"]
        Storage["SQLite Cache Layer (EF6)"]
    end
    subgraph Connectors
        SCOM["SCOM Connector (OpsMgr SQL)"]
        Nagios["Nagios Connector (MySQL/NDOUtils)"]
    end

    Dashboard --> Storage
    Dashboard --> FET
    Storage --> SCOM
    Storage --> Nagios
```

## Documentation Navigation
- [System Architecture](architecture/overview.md) — Comprehensive view of system layers, component cohesion, and execution flows.
- [XMPP Communication Stack](modules/xmpp-stack.md) — Protocol extensions, IQ stanza handlers, and real-time messaging.
- [Event Tracking & Telemetry (FET)](modules/event-tracking.md) — Non-blocking log ingestion engines and traffic analytics.
- [Dashboard & Web Modules](modules/dashboard-service.md) — Self-hosted NancyFx service, dynamic plugin loading, and REST APIs.
- [Connectors & Storage](modules/connectors-storage.md) — SCOM/Nagios integrations and SQLite persistence patterns.

## Quick Start (Build & Run)

### Prerequisites
- .NET Framework 4.5+ / Visual Studio 2015+
- SQLite runtime libraries
- Access to SCOM / Nagios database instances (optional for local mock testing)

### Build
Open and compile the primary solution files via Visual Studio or MSBuild:
```cmd
nuget restore Foreshow.Helper\Foreshow.Helper.sln
msbuild Foreshow.Helper\Foreshow.Helper.sln /p:Configuration=Release

nuget restore FsWebApp\FsWebApp.ELK.sln
msbuild FsWebApp\FsWebApp.ELK.sln /p:Configuration=Release
```

### Run FsWebApp
FsWebApp can run directly as a console app or installed as a Windows Service via Topshelf:
```cmd
FsWebApp\WebApp\FsWeb.WebApp\bin\Release\FsWeb.WebApp.exe
```

## Backlog
- Docker containerization for self-hosted dashboard service (`FsWebApp/Dockerfile` - pending legacy .NET Framework migration to .NET Core).
- Migration of legacy WCF endpoints to modern ASP.NET Core Web API / gRPC.

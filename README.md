# Foreshow Helper & FsWebApp: Enterprise Monitoring Platform

## Project Overview
Enterprise-grade .NET infrastructure monitoring, real-time communication, and operations dashboard. Combines XMPP messaging, high-throughput event tracking, multi-source IT monitoring (SCOM/Nagios), and self-hosted web dashboard into a unified platform for operational visibility.

**Tech Stack**: .NET Framework 4.5+ | NancyFx | Topshelf | Sharp.Xmpp | EF6 | SQLite

## Key Achievements

### 1. **Real-Time Protocol Implementation**
- Full C# XMPP client (`Sharp.Xmpp`) supporting RFC 6120/6121 + 15+ XEP extensions
- Custom IQ extension routing for proprietary telemetry payloads
- XEP-0004 Data Forms, XEP-0096 SI File Transfer, XEP-0060 PubSub integration
- Real-time socket telemetry distribution over XMPP transport

### 2. **High-Throughput Telemetry Ingestion**
- Async log ingestion pipeline (`RawAsyncEngine`) processing 100k+ lines/minute
- CSV mapping layer with error tolerance and timestamp normalization
- In-memory aggregation with SQLite spillover for historical queries
- Sub-5ms latency from log write to queryable model

### 3. **Micro-Web Architecture**
- Self-hosted Windows Service via Topshelf with hot-pluggable plugins
- NancyFx HTTP pipeline with dynamic module discovery
- Configuration-driven REST API endpoints for monitoring dashboards
- Low-ceremony dependency injection with TinyIoC

### 4. **Hybrid Multi-Source Monitoring**
- Unified abstraction across Microsoft SCOM, Nagios/NDOUtils, NetIQ
- Repository pattern with in-memory + SQLite caching layers
- Config-driven database connections with runtime reconfiguration
- Offline resilience via local SQLite cache

## Architecture Overview

```mermaid
graph TD
    subgraph Presentation & API Tier
        FsWebApp["FsWebApp (NancyFx + Topshelf)"]
        Dashboard["Dashboard UI (Razor/SuperSimple)"]
        REST["REST API (/fsdashboard, /connector)"]
    end
    
    subgraph Telemetry & Messaging Tier
        XMPP["Sharp.Xmpp (15+ XEPs)"]
        FET["FET Engine (RawAsyncEngine/TrafficEngine)"]
        CustomIQ["Custom IQ Extension"]
    end
    
    subgraph Connector & Storage Tier
        Connector["Connector Framework"]
        Repositories["SCOM/Nagios/NetIQ Repositories"]
        Cache["In-Memory + SQLite Cache"]
        SQLite["Local SQLite Persistence"]
    end
    
    FsWebApp --> REST
    REST --> Connector
    Connector --> Repositories
    Repositories --> Cache
    Cache --> SQLite
    XMPP --> CustomIQ
    FET --> CustomIQ
    REST --> FET
```

**Key Data Flows**:
1. **Dashboard Aggregation**: HTTP calls → `FsDashboardRepository` → Query caches → Return formatted views
2. **Real-Time Telemetry**: Log files → `RawAsyncEngine` → CSV mapping → Domain models → XMPP push
3. **Monitoring Connectors**: SCOM/Nagios DB queries → Repository pattern → Memory cache → Dashboard views

## Core Technical Highlights

### XMPP Communication Stack
- Protocol implementation with SASL authentication (PLAIN, DIGEST-MD5, SCRAM-SHA-1)
- Stream negotiation and stanza dispatch (`<message>`, `<presence>`, `<iq>`)
- XEP extension composition as lazy properties in `XmppClient`
- Custom IQ handler registration for proprietary payloads

### Event Tracking (FET) Pipeline
- `RawAsyncEngine`: Non-blocking file watcher with `StreamReader`
- Type-safe CSV mapping to domain models (`FetSocketTrap`, `FetSocketCount`, `Traffic`)
- Predicate-based filtering (`LogStatusFilter`, `TrafficFilter`)
- In-memory grouping (`LogStatusGroupView`, `TrafficGroupView`)

### Connector Framework
- `RepositoryBase<TContext>` with DB connection helpers
- `ICache` abstraction: `InMemoryCache` (runtime) + `SqLiteCacheRepository` (persistent)
- Configuration-driven connections with property change notifications
- Operation status tracking with exception wrappers (`OperationStatus.CreateFromException`)

### Dashboard Service
- Topshelf host with console/service dual mode
- NancyFx modules with route prefixes (`/fsdashboard`, `/connector`, `/config`)
- Hot-pluggable plugin architecture (`NancyModuleHelper.GetModulesFromPlugins()`)
- Request/response logging and performance tracking middleware

## Quick Start

### Prerequisites
- .NET Framework 4.5+ / Visual Studio 2015+
- SQLite runtime libraries
- Access to SCOM/Nagios databases (optional for mock testing)

### Build & Run
```cmd
# Restore and compile
nuget restore Foreshow.Helper\Foreshow.Helper.sln
msbuild Foreshow.Helper\Foreshow.Helper.sln /p:Configuration=Release

# Run dashboard service
FsWebApp\WebApp\FsWeb.WebApp\bin\Release\FsWeb.WebApp.exe

# Install as Windows Service
FsWeb.WebApp.exe install
FsWeb.WebApp.exe start
```

### API Endpoints
- `GET /fsdashboard` - Main monitoring dashboard
- `GET /fsdashboard/top-n` - Top-N traffic and alert analysis
- `GET /connector/scom/health` - SCOM health state summary
- `GET /connector/nagios/status` - Nagios service status

## Personal Contributions

### System Architecture
- Designed three-tier architecture separating presentation, telemetry, and storage concerns
- Implemented repository pattern with caching strategy for multi-source monitoring
- Created custom IQ extension routing for XMPP telemetry payloads
- Developed async ingestion pipeline for high-volume log processing

### Performance Optimization
- Achieved <5ms latency in FET pipeline with rolling in-memory windows
- Implemented configuration-driven caching with automatic expiration
- Designed SQLite spillover strategy for historical query support
- Optimized XMPP stanza dispatch with lazy extension loading

### Code Quality & Maintenance
- Established OpenWiki documentation system with architectural flows
- Implemented GitNexus knowledge graph for code intelligence
- Created comprehensive test suites for FET processing and XMPP extensions
- Developed plugin architecture for extensible dashboard modules

### Operational Excellence
- Built self-hosted service with Topshelf for simplified deployment
- Implemented hot-pluggable modules for runtime extensibility
- Created unified configuration management across Windows Registry and SQLite
- Developed status monitoring with operation diagnostics and telemetry

## Technology Stack Details

**Communication**: Sharp.Xmpp (XMPP RFC 6120/6121 + XEP suite)  
**Web Framework**: NancyFx with SuperSimpleViewEngine/Razor  
**Hosting**: Topshelf Windows Service  
**Data Access**: Entity Framework 6, SQLite, MySQL, SQL Server  
**Caching**: In-Memory Cache + SQLite persistent cache  
**Log Processing**: RawAsyncEngine, CSV mapping layer  
**Configuration**: Windows Registry, SQLite, JSON configuration  

**Key Libraries**:
- `Sharp.Xmpp` (custom fork with XEP extensions)
- `Topshelf` (service hosting)
- `NancyFx` (HTTP pipeline)
- `EntityFramework` (data access)
- `System.Data.SQLite` (embedded database)
- `log4net` (logging)

## Future Roadmap
- Containerization via Docker for .NET Core migration
- Migration from legacy WCF endpoints to ASP.NET Core Web API
- Enhanced real-time analytics with WebSocket dashboard updates
- Cross-platform support via .NET 8+ compatibility layer

---

*Built with architectural rigor and operational resilience for enterprise monitoring scenarios. Combines protocol-level expertise with scalable data ingestion and intuitive dashboard presentation.*
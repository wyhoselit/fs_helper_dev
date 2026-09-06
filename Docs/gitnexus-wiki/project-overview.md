# Project Overview

# Project Overview

## Purpose

`fs_helper_dev` is a .NET enterprise monitoring platform. Four concerns under one repo:

1. **Real-time messaging** via in-house XMPP stack (`Sharp.Xmpp`).
2. **High-throughput log/socket telemetry** ingestion (FET engine).
3. **Hybrid IT monitoring** connectors for SCOM and Nagios.
4. **Self-hosted dashboard** service (Topshelf + NancyFx).

Single solution (`Foreshow.Helper.sln`) plus a sibling dashboard solution (`FsWebApp.ELK.sln`).

## Tech Stack

| Layer | Tech |
|---|---|
| Runtime | .NET Framework 4.5+ |
| Web | NancyFx (SuperSimpleViewEngine / Razor) |
| Hosting | Topshelf (Windows Service / Console dual mode) |
| Protocol | Sharp.Xmpp (RFC 6120/6121 + 15+ XEPs) |
| Data | Entity Framework 6, SQLite, Dapper, SQL Server, MySQL |
| DI | TinyIoC |
| Logging | log4net |

## Repo Layout

Two roots, 7,663 files, 81 functional clusters:

- **`Foreshow.Helper/`** — XMPP stack, FET engine, monitoring connectors, sample apps, SQLite repo.
- **`FsWebApp/`** — Dashboard data providers (e.g. `StockQuoteDataProvider`).

Top modules by symbol count:

| Module | Symbols | Cohesion | Role |
|---|---|---|---|
| Scripts | 498 | 69% | Client libs (jQuery-UI via `AccountAtAGlance` sample) |
| Libs | 173 | 72% | Shared library code |
| Im | 62 | 56% | Image / media helpers |
| FSHelper.Repo.SqLite | 46 | 50% | SQLite repository |
| Foreshow.Helper.FET | 45 | 64% | Event Tracking engine |
| Dataforms | 43 | 64% | XEP-0004 DataForms types |
| WinSetting | 42 | 70% | Windows settings/config |
| SDK | 35 | 48% | Public SDK surface |
| Socks5 | 35 | 76% | SOCKS5 proxy helper |
| Nagios | 32 | 85% | Nagios integration |
| Sdata | 31 | 93% | SData serialization |

Cohesion ≥85% clusters (`AccountAtAGlance.Repository`, `Sdata`, `Nagios`, `Scom`, `UnitConversionLib`) are safest to refactor — narrow blast radius.

## Architecture

```mermaid
graph TD
    subgraph Presentation["Presentation & API"]
        FsWebApp["FsWebApp (NancyFx + Topshelf)"]
        Dashboard["Dashboard UI (Razor)"]
        REST["REST API (/fsdashboard, /connector)"]
    end

    subgraph Telemetry["Telemetry & Messaging"]
        XMPP["Sharp.Xmpp (15+ XEPs)"]
        FET["FET Engine (RawAsyncEngine/TrafficEngine)"]
        CustomIQ["Custom IQ Extension"]
    end

    subgraph Storage["Connector & Storage"]
        Connector["Connector Framework"]
        Repos["SCOM/Nagios/NetIQ Repositories"]
        Cache["In-Memory + SQLite Cache"]
        SQLite["Local SQLite Persistence"]
    end

    FsWebApp --> REST
    REST --> Connector
    Connector --> Repos
    Repos --> Cache
    Cache --> SQLite
    XMPP --> CustomIQ
    FET --> CustomIQ
    REST --> FET
```

## Core Subsystems

### Sharp.Xmpp

In-house C# XMPP client. Composition model: XEP extensions exposed as lazy properties on `XmppClient`.

- SASL auth: PLAIN, DIGEST-MD5, SCRAM-SHA-1.
- Stream negotiation + stanza dispatch (`<message>`, `<presence>`, `<iq>`).
- XEP-0004 DataForms is the convergence point — `FieldList` is the most-crossed symbol across all 300 indexed flows.

### FET (Foreshow Event Tracking)

Async ingestion pipeline, target 100k+ lines/min.

- `RawAsyncEngine` — non-blocking file watcher + `StreamReader`.
- CSV mapping with error tolerance + timestamp normalization.
- Domain models: `FetSocketTrap`, `FetSocketCount`, `Traffic`.
- Filters: `LogStatusFilter`, `TrafficFilter`.
- Group views: `LogStatusGroupView`, `TrafficGroupView`.
- SQLite spillover for historical queries; sub-5ms log-write-to-queryable latency.

### Connector Framework

Unified monitoring abstraction across SCOM (OpsMgr SQL), Nagios (NDOUtils MySQL), NetIQ.

- `RepositoryBase<TContext>` — DB connection helpers.
- `ICache` — `InMemoryCache` (runtime) + `SqLiteCacheRepository` (persistent).
- Config-driven connections, runtime reconfiguration, property change notifications.
- `OperationStatus.CreateFromException` — wraps errors with diagnostics.

### FsWebApp Dashboard

- Topshelf host, console/service dual mode.
- NancyFx modules: `/fsdashboard`, `/connector`, `/config`.
- Hot-pluggable plugin discovery via `NancyModuleHelper.GetModulesFromPlugins()`.
- Request/response logging + perf middleware.

## Key Execution Flows

Five flows trace the structural backbone. All converge on `Dataforms` (XEP-0004) or `StockEngine`.

### 1. XEP-0096 SI File Transfer
`OnStreamInitiationRequest` → `SelectStreamMethod` → `FeatureNegotiation.Parse` → `DataFormFactory.Create` → `RequestForm`/`DataForm` → `FieldList.Add` → `DataField.ToXmlElement`

### 2. XEP-0077 In-Band Registration
`Register` → `DataFormFactory.Create` → `RequestForm` → `DataForm` → `FieldList.Add`/`Contains` → `GetFields` → `GetFieldElements`

### 3. Dashboard Quote Request
`DataServiceController.GetQuote` → `SecurityRepository.GetSecurity` → `StockEngine` → `Init` → `InitializeTimer` → `BeginGetQuote` → `CreateRequest`

### 4. Dashboard Market Indexes
`DataServiceController.GetMarketIndexes` → `MarketsAndNewsRepository.GetMarkets` → `StockEngine` → ... → `CreateRequest`

### 5. XEP-0095 SOCKS5 Stream Initiation
`InitiateStream` → `CreateSiElement` → `CreateFeatureElement` → `FieldList.Add` → `GetFieldElements`

```mermaid
flowchart LR
    subgraph F1["XEP-0096 SI File Transfer"]
        F1a[OnStreamInitiationRequest] --> F1b[SelectStreamMethod]
        F1b --> F1c[FeatureNegotiation.Parse]
        F1c --> F1d[DataFormFactory.Create]
        F1d --> F1e[FieldList.Add]
        F1e --> F1f[DataField.ToXmlElement]
    end
    subgraph F3["Dashboard GetQuote"]
        F3a[DataServiceController.GetQuote] --> F3b[SecurityRepository.GetSecurity]
        F3b --> F3c[StockEngine.CreateRequest]
    end
    subgraph F5["XEP-0095 SOCKS5"]
        F5a[InitiateStream] --> F5b[CreateSiElement]
        F5b --> F5c[FieldList.GetFieldElements]
    end
```

## API Surface

| Endpoint | Purpose |
|---|---|
| `GET /fsdashboard` | Main monitoring dashboard |
| `GET /fsdashboard/top-n` | Top-N traffic + alert analysis |
| `GET /connector/scom/health` | SCOM health summary |
| `GET /connector/nagios/status` | Nagios service status |

## Build & Run

```cmd
nuget restore Foreshow.Helper\Foreshow.Helper.sln
msbuild Foreshow.Helper\Foreshow.Helper.sln /p:Configuration=Release

nuget restore FsWebApp\FsWebApp.ELK.sln
msbuild FsWebApp\FsWebApp.ELK.sln /p:Configuration=Release

FsWebApp\WebApp\FsWeb.WebApp\bin\Release\FsWeb.WebApp.exe

FsWeb.WebApp.exe install
FsWeb.WebApp.exe start
```

Prereqs: .NET Framework 4.5+, Visual Studio 2015+, SQLite runtime, optional SCOM/Nagios DB access for live data.

## Hot Spots & Risk

- **`FieldList`**, **`DataForm`**, **`StockEngine`** — most-crossed symbols. Run `impact()` before any edit.
- **Test modules** (`Foreshow.Helpers.FET.Tests`, `FET.TrafficLog.Tests`, `FET.LogStatus.Tests`) — cohesion 63–80%, isolated from XMPP. Safe to modify.
- **300 indexed processes**, majority `cross_community` — Sharp.Xmpp, Dataforms, Dashboard are structural hubs.

## Roadmap

- Docker / .NET Core migration.
- ASP.NET Core Web API (replace legacy WCF).
- WebSocket dashboard for real-time updates.
- .NET 8+ cross-platform support.
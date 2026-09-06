# Foreshow.Helper

# Foreshow.Helper

Shared utilities, domain data models, repository patterns, telemetry ingestion pipelines, and communication clients for Foreshow ecosystem. Targets .NET Framework 4.5.2.

```mermaid
graph TD
    FET[Foreshow.Helper.FET] --> Core[Foreshow.Helper]
    FET --> Model[Foreshow.Helper.Model]
    FET --> Repo[Foreshow.Helper.Repository]
    
    Status[Foreshow.Helper.Status] --> Repo
    Status --> Model
    
    SQLite[FSHelper.Repo.SqLite] --> Repo
    
    Comm[Foreshow.Helper.Communication] --> Model
    Comm --> Open[Foreshow.Helper-Opensources]
    
    Core --> Model
    Core --> Open
    
    Sample[Foreshow.Helper-Sample] --> Repo
    Test[Foreshow.Helper-Unit.Test] --> Core
    Test --> FET
    Test --> Comm
```

## Sub-Modules

- [Foreshow.Helper (Core)](foreshow-helper.md): Base utility classes, `InMemoryCache`, SQL helpers, compression, and HTTP extensions.
- [Foreshow.Helper.Model](foreshow-helper-model.md): Pure data structures (`AnalysisValue`, `DateRange`, `OperationStatus`) across modules. No logic.
- [Foreshow.Helper.Repository](foreshow-helper-repository.md): `DbContextScope` ambient lifetime management and Unit of Work abstractions for EF6 across SQL Server, MySQL, SQLite.
- [Foreshow.Helper.FET](foreshow-helper-fet.md): High-volume log ingestion engine. Parses traffic logs, status reports, and SNMP socket traps via `RawAsyncEngine` into repositories.
- [Foreshow.Helper.Status](foreshow-helper-status.md): Telemetry pipeline, calculation profile XML parser, and event logging via `StatusRepository` and `StatusDbContext`.
- [FSHelper.Repo.SqLite](fshelper-repo-sqlite.md): SQLite-backed persistent L2 cache repository with TTL expiry and `DbContextScope` support.
- [Foreshow.Helper.Communication](foreshow-helper-communication.md): External messaging integrations. SMTP pooling, Every8D SMS SOAP client, XMPP chat, UNC network shares.
- [Foreshow.Helper-Opensources](foreshow-helper-opensources.md): Third-party integrations including MLang COM wrappers (`EncodingTools`) and Sharp.Xmpp protocol extensions.
- [Foreshow.Helper-Sample](foreshow-helper-sample.md): MVC reference implementation (`AccountAtAGlance`) using Repository and Model patterns.
- [Foreshow.Helper-Unit.Test](foreshow-helper-unit-test.md): Test suite covering communication, parsing, cache, and repository flows.

## Cross-Module Workflows

### Telemetry Pipeline
1. `Foreshow.Helper.FET` ingest raw log files using `LogFileConfiguration` and `FileHelper` from `Foreshow.Helper`.
2. Telemetry stream parsed into domain entities (`Traffic`, `LogStatus`, `FetSocketTrap`).
3. Aggregated states write to EF database context managed by `Foreshow.Helper.Repository` scopes or query cached data via `FSHelper.Repo.SqLite`.

### Alert & Notification Pipeline
1. Status calculations or FET parser emit threshold breach via `AnalysisValue` from `Foreshow.Helper.Model`.
2. Notification triggers `Foreshow.Helper.Communication` dispatchers (`Every8DAccesser`, SMTP `MailSender`, or `Sharp.Xmpp`).
3. Output messages validated with encoding helpers from `Foreshow.Helper-Opensources`.
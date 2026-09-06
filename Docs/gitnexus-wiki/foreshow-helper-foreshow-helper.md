# Foreshow.Helper — Foreshow.Helper

# Foreshow.Helper

`Foreshow.Helper` provide core shared utilities, data structures, and helper components across Foreshow ecosystem. Solution organize monitoring adapters, database repositories, serialization tools, and network communication layers.

## Architecture

Solution group internal modules, tests, third-party integrations:

```mermaid
graph TD
    Helper["Foreshow.Helper (Core)"]
    Model["Foreshow.Helper.Model"]
    Repo["Foreshow.Helper.Repository"]
    Comm["Foreshow.Helper.Communication"]
    SQLite["FSHelper.Repo.SqLite"]
    Ext["Open Source / External Libs"]

    Helper --> Model
    Repo --> Model
    SQLite --> Repo
    Comm --> Helper
    Helper --> Ext
```

### Core Projects

* **`Foreshow.Helper`**: Main utility assembly. Handle cross-cutting concerns (JSON manipulation, time period calculations, logging).
* **`Foreshow.Helper.Model`**: Domain models, DTOs, data contracts.
* **`Foreshow.Helper.Repository`**: Data access contracts and base repository implementations.
* **`FSHelper.Repo.SqLite`**: SQLite-backed repository implementation using `SQLite.CodeFirst` and Entity Framework 6.
* **`Foreshow.Helper.Communication`**: Network protocol and transport layers (XMPP, messaging).

### Vendored & Integrated Libraries

* **`Sharp.Xmpp`**: XMPP protocol implementation. Use `ARSoft.Tools.Net`, `BouncyCastle`.
* **`NetSerializer`**: Fast binary serialization runtime.
* **`System.Linq.Dynamic`**: Dynamic LINQ query parsing over string expressions.
* **`UnitConversionLib`**: Physical unit measurement conversion utilities.
* **`EncodingTools`**: Character encoding detection and conversion utilities.

---

## NuGet Dependencies

`Foreshow.Helper` direct project dependencies:

| Package | Version | Purpose |
| :--- | :--- | :--- |
| `log4net` | 2.0.5 | Application logging |
| `Newtonsoft.Json` | 7.0.1 | JSON serialization / deserialization |
| `TimePeriodLibrary.NET` | 2.0.0 | Date and time interval calculations |
| `Unity` | 2.1.505.2 | Inversion of control / dependency injection |

Sibling modules additionally use:
* `EntityFramework` (6.1.3) + `SQLite.CodeFirst` (1.0.0.0) + `System.Data.SQLite` (1.0.99.0)
* `Costura.Fody` (1.3.3.0) for dependency embedding
* `CsvHelper` (2.13.5.0) for tabular parsing

---

## Build & Test

### Build Configuration

Target framework: .NET Framework (Visual Studio 2014 / 2015 format, v12.00).

```shell
nuget restore Foreshow.Helper.sln
msbuild Foreshow.Helper.sln /p:Configuration=Release /p:Platform="Any CPU"
```

### Test Projects

Solution include test suites in `FSHelper.Unit.Test/`:

* **`Foreshow.HelperTests`**: Unit tests for core helper routines.
* **`CommunicationTests`**: Transport and socket connectivity validation.
* **`CsvHelperTests`**: CSV parsing/export validation.
* **`FSHelper.Repo.SqLiteTests`**: SQLite DB operations and schema migrations.
* **`NetSerializerTests`**: Binary serialization performance and roundtrip tests.
* **`EncodingToolsTests`**: String encoding conversion validation.
* **`xmpp.S22.Test`**: Sample test suite for XMPP integration.
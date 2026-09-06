# Other — Foreshow.Helper

# Foreshow.Helper Module Documentation

## Overview

Foreshow.Helper is a .NET solution providing utility libraries for enterprise applications. The solution organizes functionality into separate class libraries following separation of concerns.

## Solution Structure

```
Foreshow.Helper.sln
├── Foreshow.Helper (Main library)
├── Foreshow.Helper.Model (Data models)
├── Foreshow.Helper.Repository (Data access)
├── Foreshow.Helper.Communication (Network protocols)
├── Foreshow.Helper.FET (File processing)
├── FSHelper.Repo.SqLite (SQLite repository)
├── Sharp.Xmpp (XMPP client)
├── UnitConversionLib (Unit conversions)
└── Various test projects
```

## Key Projects

### Foreshow.Helper
Core utility library with general-purpose helper classes.

**Dependencies:**
- log4net 2.0.5 (logging)
- Newtonsoft.Json 7.0.1 (JSON serialization)
- TimePeriodLibrary.NET 2.0.0 (time period handling)

### Foreshow.Helper.Model
Contains data transfer objects (DTOs) and entity models.

**Dependencies:**
- log4net 2.0.5

### Foreshow.Helper.Repository
Data access layer using Entity Framework.

**Dependencies:**
- EntityFramework 6.1.3
- log4net 2.0.5
- Newtonsoft.Json 7.0.1
- System.Data.SQLite 1.0.99.0

### Foreshow.Helper.Communication
Network communication utilities.

**Dependencies:**
- log4net 2.0.5

### Foreshow.Helper.FET
File processing and transformation utilities.

**Dependencies:**
- AutoMapper 4.1.1
- CsvHelper 2.13.5.0
- EntityFramework 6.1.3
- log4net 2.0.5
- Newtonsoft.Json 7.0.1
- TimePeriodLibrary.NET 2.0.0

## Architecture Diagram

```mermaid
graph TD
    A[Application] --> B[Foreshow.Helper]
    B --> C[Foreshow.Helper.Model]
    B --> D[Foreshow.Helper.Repository]
    B --> E[Foreshow.Helper.Communication]
    D --> F[EntityFramework]
    D --> G[System.Data.SQLite]
    H[Foreshow.Helper.FET] --> B
    H --> I[CsvHelper]
    H --> J[AutoMapper]
```

## Package Dependencies

The solution uses NuGet for dependency management with key packages:

| Package | Version | Used By |
|---------|---------|---------|
| EntityFramework | 6.1.3 | Repository projects |
| log4net | 2.0.5 | All projects |
| Newtonsoft.Json | 7.0.1 | Helper, Repository, FET |
| System.Data.SQLite | 1.0.99.0 | SQLite repository |

## Build Configuration

Solution configured for:
- .NET Framework 4.5+
- Debug and Release configurations
- x86, x64, AnyCPU platforms

## Testing

Test projects include:
- Foreshow.HelperTests
- CommunicationTests
- CsvHelperTests
- FSHelper.Repo.SqLiteTests

## NuGet Configuration

Uses local NuGet packages folder with NuGet.exe for package restore.
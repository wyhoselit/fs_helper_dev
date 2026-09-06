# Tests

# Tests Module

## Overview

The **Tests** module provides comprehensive test coverage for the Foreshow Helper library ecosystem. It validates both general-purpose utility components and specialized network traffic processing functionality through MSTest-based unit tests.

## Sub-modules

| Module | Focus Area |
|--------|------------|
| [Tests — FSHelper.Unit.Test](tests-fshelper-unit-test.md) | Extension methods, helper classes, communication services, CSV/JSON processing |
| [Tests — FSHelper.FET](tests-fshelper-fet.md) | Network traffic logs, log status operations, socket count/trap repositories |

## Architecture

```mermaid
flowchart TB
    subgraph Unit Tests
        A[Extension Methods]
        B[Communication<br/>Every8d/Mail/Xmpp]
        C[Data Processing<br/>CSV/JSON/DataTable]
        D[Infrastructure<br/>Cache/DB]
    end
    
    subgraph FET Tests
        E[Traffic Log Parsing]
        F[Log Status<br/>Node/Group Ops]
        G[Socket Count/Trap<br/>Repositories]
    end
    
    A --> E
    C --> F
    D --> G
```

## Cross-module Integration

The test suites share common patterns and dependencies:

- **Configuration Management** — Both modules use `GetConfig` patterns for test setup, particularly in traffic and log status repository tests
- **Temp Log Folders** — FET tests coordinate temporary folder management across `TrafficRepositoryTests` and `LogStatusRepositoryTests` for isolated test execution
- **Data Transformation** — Extension method tests in Unit.Test validate the same data pipelines used by FET's traffic log processing

## Key Workflows

### Traffic Log Processing Pipeline
Tests in FSHelper.FET validate the complete flow from configuration loading through traffic log aggregation. The `TrafficRepositoryTests` coordinate with `LogStatusRepositoryTests` to ensure state changes are tracked correctly during multi-log processing scenarios.

### Encoding and Data Conversion
FSHelper.Unit.Test's `StringExtensionsTests` (Big5/UTF-8 encoding) and `IEnumerableExtensionsTests` (array transformations) validate the foundational data handling that FET modules depend on for parsing network traffic data.

## Running Tests

Both test modules use the MSTest framework. Execute via Visual Studio Test Explorer or `dotnet test` for the respective test projects.
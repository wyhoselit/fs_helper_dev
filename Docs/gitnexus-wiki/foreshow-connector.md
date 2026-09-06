# Foreshow.Connector

# Foreshow.Connector

## Purpose
Unified data access layer for SCOM and SQL Server monitoring telemetry. Bridges raw database schemas to application-level consumption via ORM and structured query sets.

## Sub-modules
* [Scom.CodeFirst.Models](scom-codefirst-models.md): EF6 ORM bridge. Maps SCOM `OperationsManager` views to C# POCOs.
* [FsConnectorQuery](fsconnectorquery.md): SQL Server query repository. Provides specialized T-SQL for NetIQ, SCOM, and health status reporting.

## Architecture
```mermaid
graph TD
    App[Application Layer] --> Models[Scom.CodeFirst.Models]
    App --> Queries[FsConnectorQuery]
    Models --> SCOM[(OperationsManager DB)]
    Queries --> SQL[(SQL Server Instances)]
```

## Workflows
1. **Strongly-typed Access**: Use `Scom.CodeFirst.Models` for object-oriented interaction with SCOM schema.
2. **Raw Data Retrieval**: Use `FsConnectorQuery` for high-performance bulk data extraction or complex monitoring logic not covered by EF mappings.
3. **Hybrid Integration**: Combine `Scom.CodeFirst.Models` for entity metadata and `FsConnectorQuery` for performance-critical status snapshots.
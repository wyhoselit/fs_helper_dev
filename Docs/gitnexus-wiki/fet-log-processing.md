# FET Log Processing

# FET Log Processing Module

## Purpose
Automate ingestion, parsing, caching, and lifecycle management of FET (Foreshow Event/Traffic) log files. Converts raw CSV logs into structured objects for querying and reporting.

## Architecture
Module uses repository pattern to abstract data access. `RawAsyncEngine` handles file I/O and CSV parsing. `LogFileConfiguration` manages folder paths and retention policies.

```mermaid
graph TD
    Repo[Repository] --> Engine[Engine]
    Engine --> Raw[RawAsyncEngine]
    Raw --> Config[LogFileConfiguration]
    Raw --> Cache[InMemoryCache]
    Raw --> FS[File System]
```

## Key Components

### 1. Repositories (`FetSocketCountRepository`, `FetSocketTrapRepository`, `LogStatusRepository`)
*   **Role:** Entry points for data access.
*   **Function:** Expose `GetAll...` and `Get...Group` methods.
*   **Logic:** Use `GetCacheNodes()` to fetch data, triggering `RawAsyncEngine` updates if cache is stale or missing.

### 2. Engines (`FetSocketCountEngine`, `FetSocketTrapEngine`, `LogStatusEngine`)
*   **Role:** Orchestrate raw data retrieval.
*   **Function:** Instantiate `RawAsyncEngine` with specific `LogFileConfiguration` to parse logs into domain models.

### 3. RawAsyncEngine
*   **Role:** Core processing unit.
*   **Logic:**
    *   `UpdateAllRawHistory<T>`: Scans log folders, parses CSVs, and saves results to binary cache/history files.
    *   `ParseLogSaveHistory<T>`: Maps CSV rows to objects using `CsvClassMap` definitions.
    *   `SaveCacheProcess`: Manages file lifecycle (Lock → Success → Cache/History).

### 4. Configuration Extensions (`LogFileConfigurationExtensions`)
*   **Role:** Maintenance and cleanup.
*   **Function:** Purges old logs, backups, and cache files based on `HistorySavePeriod` and `BackupSavePeriod`.

## Data Flow
1.  **Request:** Repository receives query.
2.  **Cache Check:** `GetCacheNodes` checks `InMemoryCache`.
3.  **Ingestion:** If empty, `RawAsyncEngine` reads files from `LogFolder`.
4.  **Parsing:** `CsvHelper` maps rows to models.
5.  **Persistence:** Processed data saved to `CacheFolder` (binary) for fast subsequent access.
6.  **Cleanup:** `CleanLogFolder` runs periodically to enforce retention.

## Integration
*   **Dependencies:** `log4net` (logging), `CsvHelper` (parsing), `Foreshow.Helper.Windows` (file system abstraction).
*   **Extensibility:** Add new log types by creating a new `Repository`, `Engine`, and `CsvClassMap`.
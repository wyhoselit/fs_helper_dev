# Other — Release.Packages-FsLibs.Fet

# Module: Release.Packages-FsLibs.Fet (Logging Configuration)

## Purpose
Centralized logging configuration for `FsLibs.Fet` using `log4net`. Defines log routing, formatting, and retention policies.

## Components

### 1. Console Appender
*   **Target:** Standard Output.
*   **Level:** `INFO` to `FATAL`.
*   **Format:** `[%date] %5level [%thread] - %message`.

### 2. RollingError Appender
*   **Target:** `Logs\FSHelper_Error_yyyyMMdd.log`.
*   **Level:** `ERROR` to `FATAL`.
*   **Policy:** Composite (Size + Date).
*   **Limit:** 2MB per file, 2 backups.
*   **Locking:** `MinimalLock` (allows concurrent access).

### 3. RollingFile Appender
*   **Target:** `Logs\FSHelper_yyyyMMdd.log`.
*   **Level:** `DEBUG` to `WARN`.
*   **Policy:** Composite (Size + Date).
*   **Limit:** 2MB per file, 2 backups.
*   **Locking:** `MinimalLock`.

## Architecture
```mermaid
graph TD
    Root[Root Logger] --> Console
    Root --> RollingError
    Root --> RollingFile
```

## Integration
*   **File Path:** `Release.Packages/FsLibs.Fet/FSHelper.Log.config`.
*   **Usage:** Load via `log4net.Config.XmlConfigurator` at application startup.
*   **Dependencies:** Requires `log4net` NuGet package.

## Constraints
*   `MinimalLock` used to prevent file access conflicts.
*   Log rotation capped at 2MB to prevent disk exhaustion.
*   `staticLogFileName` set to `false` to support date-stamped filenames.
# Other — Release.Packages-FsLibs.Nagios

# Module: Release.Packages-FsLibs.Nagios

## Purpose
Provides logging infrastructure for Nagios-related file system operations. Standardizes log output format and rotation policies via `log4net`.

## Configuration
Module relies on `FSHelper.Log.config` for `log4net` initialization.

### Appenders
*   **Console**: Outputs `INFO` to `FATAL` level logs to standard output.
*   **RollingFile**: 
    *   Path: `Logs\.log`
    *   Rotation: Composite (Size + Date).
    *   Limit: 2MB per file, 2 backups.
    *   Locking: `MinimalLock` (allows concurrent access).

## Architecture
```mermaid
graph TD
    A[Application] --> B[log4net]
    B --> C[ConsoleAppender]
    B --> D[RollingFileAppender]
```

## Integration
*   Load `FSHelper.Log.config` during application startup.
*   Ensure `log4net` assembly is referenced in host project.
*   `FSHelper.Nagios.Repository.dll.config` remains empty; no specific repository settings defined.

`FSHelper.Log.config` → skipped: programmatic configuration, add when: runtime log level adjustment required.
# Other — Release.Packages-FsLibs.Repo.SQLite

# FsLibs.Repo.SQLite — Configuration Module

This module provides runtime configuration for the `FSHelper.Repo.SqLite` library, handling logging infrastructure via log4net and .NET Framework runtime binding redirects.

## Overview

The module contains two XML configuration files:

1. **FSHelper.Log.config** — Log4net logging configuration
2. **FSHelper.Repo.SqLite.dll.config** — .NET assembly binding redirects

These files are consumed at runtime by the SQLite repository library. Neither file contains executable code; they define behavior through declarative configuration.

---

## Logging Configuration (FSHelper.Log.config)

### Log Levels and Appenders

The logging system uses log4net with four appenders, each targeting a different output channel and log level:

| Appender | Type | Log Levels | Output |
|----------|------|------------|--------|
| Console | ConsoleAppender | INFO–FATAL | Standard output |
| RollingError | RollingFileAppender | ERROR–FATAL | `Logs/.log` with date pattern |
| RollingInfo | RollingFileAppender | INFO–FATAL | `Logs/.log` with date pattern |
| RollingDebug | RollingFileAppender | DEBUG–FATAL | `Logs/.log` with date pattern |

### Rolling File Behavior

All three file appenders share similar rolling configuration:

- **Maximum file size**: 2MB per file
- **Rolling style**: Composite (size + date)
- **Max rollbacks**: 2 backup files
- **Locking model**: MinimalLock (allows concurrent access)
- **Append mode**: Enabled (preserves existing logs)

Each appender uses a distinct date pattern embedded in the filename:

- Error logs: `FSHelper_Error_MMdd`
- Info logs: `FSHelper_Info_dd`
- Debug logs: `FSHelper_Debug_dd`

### Log Message Format

File appenders use the pattern:
```
[%date] [%thread](%file:%line) [%5level] %logger - %message%newline
```

This includes timestamp, thread ID, source file and line number, log level, logger name, and the message.

Console appender uses a simpler format without source location:
```
[%date] %5level [%thread] - %message%newline
```

### Root Logger

The root logger is set to `DEBUG` level, meaning all debug and higher messages flow through. All four appenders are attached to the root logger, so a single ERROR message, for example, appears in Console, RollingError, RollingInfo, and RollingDebug files simultaneously.

---

## Runtime Configuration (FSHelper.Repo.SqLite.dll.config)

### Target Framework

Requires .NET Framework 4.5.2 runtime.

### Assembly Binding Redirects

Two binding redirects ensure version compatibility:

**System.Data.SQLite**
- Redirects versions 0.0.0.0–1.0.105.2 → 1.0.105.2
- Public key token: `db937bc2d44ff139`

**MySql.Data**
- Redirects versions 0.0.0.0–6.9.9.0 → 6.9.9.0
- Public key token: `c5687fc88969c44d`

The MySQL redirect suggests this SQLite repository module shares dependencies with a MySQL-based counterpart, likely part of a broader data access layer that supports multiple database backends.

---

## Architecture

```mermaid
graph TD
    A[FSHelper.Repo.SqLite Library] --> B[FSHelper.Repo.SqLite.dll.config]
    A --> C[FSHelper.Log.config]
    B --> D[System.Data.SQLite 1.0.105.2]
    B --> E[MySql.Data 6.9.9.0]
    C --> F[Console Output]
    C --> G[Error Log Files]
    C --> H[Info Log Files]
    C --> I[Debug Log Files]
```

---

## Usage Notes

- Log files are written to a `Logs` directory relative to the working directory
- The `preserveLogFileNameExtension` setting ensures `.log` extensions remain after date patterns are applied
- Binding redirects are necessary because the library targets .NET Framework; if consuming code runs on .NET Core or .NET 5+, these redirects may be unnecessary

---

## Related Modules

This configuration supports the SQLite repository implementation. The presence of MySQL binding redirects indicates a companion module (`FSHelper.Repo.MySql` or similar) likely exists in the broader `FsLibs.Repo` namespace.
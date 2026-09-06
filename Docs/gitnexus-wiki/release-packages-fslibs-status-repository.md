# Release.Packages — FsLibs.Status.Repository

# Release.Packages — FsLibs.Status.Repository

## Overview

Module contains log4net logging configuration for `FsLibs.Status.Repository` components. Configures log levels, formatting patterns, output sinks, and file rotation policies.

Config file: `Release.Packages/FsLibs.Status.Repository/FSHelper.Log.config`

## Architecture & Log Flow

Root logger minimum level: `INFO`. Routes events across three appenders based on log severity.

```mermaid
graph TD
    Root[Root Logger: INFO] --> Console[Console Appender]
    Root --> RollingError[RollingError Appender]
    Root --> RollingFile[RollingFile Appender]

    Console -->|INFO to FATAL| StdOut[Console Output]
    RollingError -->|ERROR to FATAL| ErrorLog[Logs/FSHelper_Error_yyyyMMdd.log]
    RollingFile -->|DEBUG to WARN| GeneralLog[Logs/FSHelper_yyyyMMdd.log]
```

## Appender Details

### 1. Console (`log4net.Appender.ConsoleAppender`)
* Target: Standard output.
* Level filter: `INFO` to `FATAL`.
* Pattern: `[%date] %5level [%thread]  - %message%newline`

### 2. RollingError (`log4net.Appender.RollingFileAppender`)
* Target: `Logs/FSHelper_Error_yyyyMMdd.log`
* Level filter: `ERROR` to `FATAL`.
* Locking: `MinimalLock` (releases file handle between writes).
* Rotation strategy: `Composite` (date + file size).
* Size limits: 2MB max file size, 2 backup files retained.
* Pattern: `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` (captures source file and line number).

### 3. RollingFile (`log4net.Appender.RollingFileAppender`)
* Target: `Logs/FSHelper_yyyyMMdd.log`
* Level filter: `DEBUG` to `WARN`. Root level `INFO` limits actual capture to `INFO` and `WARN`.
* Locking: `MinimalLock`.
* Rotation strategy: `Composite` (date + file size).
* Size limits: 2MB max file size, 2 backup files retained.
* Pattern: `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline`

## Key Settings Summary

| Setting | Value | Notes |
| :--- | :--- | :--- |
| Root Level | `INFO` | Ignores `DEBUG` messages despite `RollingFile` filter bounds |
| File Locking | `FileAppender+MinimalLock` | Allows multi-process access, slight I/O overhead |
| Rolling Policy | `Composite` | Rolls on date change (`yyyyMMdd`) or file exceeding 2MB |
| File Retention | `maxSizeRollBackups = 2` | Max 3 files per naming pattern (1 active, 2 archived) |
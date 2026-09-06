# Release.Packages — FsLibs.Scom.Repo

# Release.Packages — FsLibs.Scom.Repo

Package distribution directory for SCOM repository library runtime configuration. Contains Log4net logging rules and assembly configuration for `FSHelper.Scom.Repository.dll`.

## Module Files

| File | Purpose |
|---|---|
| `FSHelper.Log.config` | Log4net configuration for console and rolling file output. |
| `FSHelper.Scom.Repository.dll.config` | Application configuration placeholder for `FSHelper.Scom.Repository.dll`. |

## Logging Configuration (`FSHelper.Log.config`)

Root logger level set to `DEBUG`. Emits to two appenders:

```
[Root Logger: DEBUG]
  ├── ConsoleAppender (INFO to FATAL)
  └── RollingFileAppender (DEBUG to FATAL, Logs\*.log)
```

### 1. Console Appender (`Console`)
- **Type**: `log4net.Appender.ConsoleAppender`
- **Level Filter**: `INFO` minimum, `FATAL` maximum (`DEBUG` suppressed).
- **Format**: `[%date] %5level [%thread]  - %message%newline`

### 2. Rolling File Appender (`RollingFile`)
- **Type**: `log4net.Appender.RollingFileAppender`
- **File Pattern**: `Logs\FSHelper_yyyyMMdd.log` (`Logs\\.log` base with date pattern `'FSHelper'_yyyyMMdd`)
- **Locking**: `log4net.Appender.FileAppender+MinimalLock` (allows multiple processes write access).
- **Rolling Strategy**: `Composite` (rolls on both date and size).
- **Size Limit**: 2MB per file (`maximumFileSize = 2MB`), maximum 2 backup files (`maxSizeRollBackups = 2`).
- **Append**: Enabled (`appendToFile = true`).
- **Format**: `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` (includes source file and line info).

## Assembly Configuration (`FSHelper.Scom.Repository.dll.config`)

Empty configuration file. Reserved for runtime .NET framework binding redirects or SCOM connection parameters. Add settings here when target runtime requires connection strings or assembly redirections.
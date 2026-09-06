# Other — Release.Packages-FsLibs

# Other – Release.Packages‑FsLibs

## Purpose
Provide log4net configuration for FSHelper utilities. Define console and rolling file appenders for different log levels. Centralize logging behavior for all modules that import `FSHelper`.

## File
`Release.Packages/FsLibs/FSHelper.Log.config`

## Key Components  

### Appenders
- **Console** – outputs INFO‑FATAL to stdout. Pattern `[%date] %5level [%thread]  - %message%newline`.
- **RollingError** – writes ERROR‑FATAL to `Logs\.log`. Rolls by size (2 MB) and count (2). Pattern includes file name and line.
- **RollingInfo** – writes INFO‑FATAL to same log file. Same rolling policy as error appender.
- **RollingDebug** – writes DEBUG‑FATAL to same log file. Same rolling policy as error appender.

All file appenders use `log4net.Appender.FileAppender+MinimalLock` for low‑contention writes.

### Filters
Each appender limited by `log4net.Filter.LevelRangeFilter`:
- Console: INFO‑FATAL
- RollingError: ERROR‑FATAL
- RollingInfo: INFO‑FATAL
- RollingDebug: DEBUG‑FATAL

### Root Logger
- Level set to `DEBUG` (captures all levels).
- References all four appenders.

## Usage
1. Place `FSHelper.Log.config` beside executable or ensure `<log4net configSource="FSHelper.Log.config"/>` in main config.
2. Create `Logs` directory with write permission for process account.
3. Call `log4net.Config.XmlConfigurator.Configure()` early (e.g., static ctor of FSHelper) to load config.
4. Obtain logger via `ILog log = LogManager.GetLogger(typeof(SomeClass));`.
5. Use `log.Debug/Info/Warn/Error/Fatal` as needed; messages routed per level to appropriate appender.

## Integration Points
- No internal calls; config consumed by log4net runtime.
- No outgoing calls; does not depend on other modules.
- Any component that references `log4net` and loads this config participates.

## Diagram
```mermaid
flowchart TD
    Console -->|INFO‑FATAL| Root
    RollingError -->|ERROR‑FATAL| Root
    RollingInfo -->|INFO‑FATAL| Root
    RollingDebug -->|DEBUG‑FATAL| Root
```

## Maintenance
- Adjust `<level value="...">` to change global minimum log level.
- Modify `<maximumFileSize>` or `<maxSizeRollBackups>` to control log retention.
- Add `<maxDateRollBackups>` if date‑based retention needed.
# Release.Packages — FsLibs.Repo.SQLite



# Release.Packages — FsLibs.Repo.SQLite

Configuration-only module. No managed code, no executable logic. Provides runtime configuration for the FsLibs.Repo.SQLite package.

## Contents

- [FSHelper.Log.config](#fshelperlogconfig)
- [FSHelper.Repo.SqLite.dll.config](#fhelpersreposqldllconfig)

---

## FSHelper.Log.config

log4net configuration. Controls logging output destinations, formats, and severity thresholds.

### Appenders

| Appender | Type | Target | Levels | Roll behavior |
|----------|------|--------|--------|---------------|
| `Console` | `ConsoleAppender` | stdout | INFO–FATAL | — |
| `RollingError` | `RollingFileAppender` | `Logs\FSHelper_Error_MMdd.log` | ERROR–FATAL | 2 MB size limit, 2 backups, composite date/size roll |
| `RollingInfo` | `RollingFileAppender` | `Logs\FSHelper_Info_dd.log` | INFO–FATAL | 2 MB size limit, 2 backups, composite date/size roll |
| `RollingDebug` | `RollingFileAppender` | `Logs\FSHelper_Debug_dd.log` | DEBUG–FATAL | 2 MB size limit, 2 backups, composite date/size roll |

All file appenders use `MinimalLock` for cross-process safety. `staticLogFileName="false"` with `preserveLogFileNameExtension="true"` means rolled files retain the `.log` extension.

### Root logger

- Threshold: `DEBUG` (captures everything)
- References all four appenders

### Log format

Pattern: `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline`

File appenders include caller file name and line number. Console appender omits file/line for brevity.

### Usage

This file must sit alongside the executable or be explicitly loaded via `log4net.Config.XmlConfigurator.Configure(new FileInfo("FSHelper.Log.config"))`. The assembly that uses log4net must reference log4net.dll and call `XmlConfigurator.Configure()` at startup before any logging occurs.

---

## FSHelper.Repo.SqLite.dll.config

Assembly binding redirect configuration for the SQLite and MySQL data providers.

### Redirects

| Assembly | Old version range | Redirect target |
|----------|-------------------|-----------------|
| `System.Data.SQLite` | 0.0.0.0–1.0.105.2 | 1.0.105.2 |
| `MySql.Data` | 0.0.0.0–6.9.9.0 | 6.9.9.0 |

### Purpose

Prevents runtime failures when a dependent assembly references a different minor version of these data providers than the one installed. The runtime loads the redirected version instead of failing to bind.

### Usage

This file must be named `<assemblyname>.dll.config` and placed in the same directory as the assembly it configures. The CLR automatically applies binding redirects from this file when loading the assembly.

---

## Module role

FsLibs.Repo.SQLite is a package within the `Release.Packages` distribution set. It provides SQLite data access capabilities (via `System.Data.SQLite`) and MySQL support (via `MySql.Data`) for applications built on the FsLibs framework. The two config files handle:

- **Logging**: structured log output to console and rotating files, separated by severity level.
- **Binding redirects**: ensures consistent data provider versions across the application and its dependencies.

No code is shipped in this module; it is configuration only. The actual SQLite/MySQL data access logic lives in the dependent assemblies that consume these configuration files.
# Release.Packages — FsLibs.Repository

# Release.Packages — FsLibs.Repository

Runtime configuration module for `Foreshow.Helper.Repository.dll`. Provide database provider mappings for Entity Framework 6 and log4net output targets.

## Component Configurations

```
FsLibs.Repository/
├── FSHelper.Log.config                      # Log4net pipeline configuration
└── Foreshow.Helper.Repository.dll.config   # EF6 providers + DbProviderFactories
```

---

### 1. Database & ORM Config (`Foreshow.Helper.Repository.dll.config`)

Configure Entity Framework 6 runtime data providers, ADO.NET factories, assembly redirects.

#### EF6 Providers (`<entityFramework>`)
* `MySql.Data.MySqlClient`: `MySql.Data.MySqlClient.MySqlProviderServices, MySql.Data.Entity.EF6, Version=6.9.9.0`
* `System.Data.SQLite.EF6`: `System.Data.SQLite.EF6.SQLiteProviderServices, System.Data.SQLite.EF6`

#### DbProviderFactories (`<system.data>`)
* `MySql.Data.MySqlClient` → `MySql.Data.MySqlClient.MySqlClientFactory, MySql.Data, Version=6.9.9.0`
* `System.Data.SQLite.EF6` → `System.Data.SQLite.EF6.SQLiteProviderFactory, System.Data.SQLite.EF6`
* `System.Data.SQLite` → `System.Data.SQLite.SQLiteFactory, System.Data.SQLite`

#### Assembly Redirects (`<runtime>`)
* `MySql.Data` redirects versions `0.0.0.0-6.9.9.0` to `6.9.9.0`.

---

### 2. Logging Config (`FSHelper.Log.config`)

Log4net root config at `DEBUG` level. Routes logs to four separate appenders:

| Appender | Type | Target / File Pattern | Range Filter | Max Size | Max Backups | File Locking |
|---|---|---|---|---|---|---|
| `Console` | `ConsoleAppender` | StdOut | `INFO` to `FATAL` | N/A | N/A | N/A |
| `RollingError` | `RollingFileAppender` | `Logs\FSHelper_Error_MMdd.log` | `ERROR` to `FATAL` | 2MB | 2 | `MinimalLock` |
| `RollingInfo` | `RollingFileAppender` | `Logs\FSHelper_Info_dd.log` | `INFO` to `FATAL` | 2MB | 2 | `MinimalLock` |
| `RollingDebug` | `RollingFileAppender` | `Logs\FSHelper_Debug_dd.log` | `DEBUG` to `FATAL` | 2MB | 2 | `MinimalLock` |

#### Layout Patterns
* Console: `[%date] %5level [%thread]  - %message%newline`
* Rolling files: `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline`

---

## Deployment Requirements
* Copy `.config` files to app root next to `Foreshow.Helper.Repository.dll`.
* Process identity require write permissions on `Logs\` directory.
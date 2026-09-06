# Release.Packages — FsWebProvider-4.2

# Release.Packages — FsWebProvider-4.2

Deployment package and runtime logging configuration for `FsWebProvider` component inside B-Scada StatusEnterprise.

## Structure

```
FsWebProvider-4.2/
├── getadmin-install.vbs        # UAC elevation wrapper
├── install.cmd                 # Service lifecycle and file deployment script
└── Fsdashboard/
    └── FSHelper.Log.config     # log4net configuration for FSHelper
```

---

## Deployment Flow

```mermaid
flowchart TD
    A[getadmin-install.vbs] -->|Elevate UAC| B[install.cmd]
    B --> C[Set Target Directory]
    C --> D[Kill UI Processes]
    D --> E[Stop Windows Services]
    E --> F[Copy FsDashboard files]
    F --> G[Start Windows Services]
```

### 1. UAC Elevation (`getadmin-install.vbs`)
Invokes `install.cmd` with elevated administrative privileges via `ShellExecute` verb `runas`.

### 2. Deployment Script (`install.cmd`)
Automates target validation, process shutdown, file synchronization, and service restart.

#### Parameters
* `%1` *(optional)*: Target install directory path. Defaults to `C:\Program Files\B-Scada\StatusEnterprise`. Prompts user if default does not exist.

#### Process and Service Management
1. **Terminates UI/Designer processes**:
   * `Status.DataConnector.Configuration.exe`
   * `status.datamodel.datamodeldesigner.exe`
2. **Stops Windows Services & kills lingering processes**:
   * Service `StatusDataConnector` $\rightarrow$ kills `Status.DataConnector.Server.exe`
   * Service `StatusEnterpriseServer` $\rightarrow$ kills `StatusEnterpriseServer.exe`
3. **Deploys assets**:
   * Copies `.\FsDashboard` recursively to target install directory via `xcopy /E /Y /I`.
4. **Restarts Windows Services**:
   * `StatusDataConnector`
   * `StatusEnterpriseServer`

---

## Logging Configuration (`FSHelper.Log.config`)

log4net configuration for `FSHelper`. Log root level: `DEBUG`. Log output target: `Logs/`.

### Appenders

| Appender | Target | Pattern / Filter | Max Size | Backups | Lock Model |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `Console` | Console output | `[%date] %5level [%thread] - %message%newline` (Min: `INFO`, Max: `FATAL`) | N/A | N/A | N/A |
| `RollingError` | `Logs\FSHelper_Error_MMdd.log` | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` (Min: `ERROR`, Max: `FATAL`) | 2 MB | 2 | `MinimalLock` |
| `RollingInfo` | `Logs\FSHelper_Info_dd.log` | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` (Min: `INFO`, Max: `FATAL`) | 2 MB | 2 | `MinimalLock` |
| `RollingDebug` | `Logs\FSHelper_Debug_dd.log` | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` (Min: `DEBUG`, Max: `FATAL`) | 2 MB | 2 | `MinimalLock` |

### Notes
* Uses `Composite` rolling style (date and file size).
* All file appenders use `log4net.Appender.FileAppender+MinimalLock` to allow multi-process write access without handle locking collisions.
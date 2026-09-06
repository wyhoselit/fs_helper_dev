# Release.Packages — FsWebProvider-5.3

# Release.Packages — FsWebProvider-5.3

Deployment package for `FsWebProvider-5.3`. Deploys `FsDashboard` assets and logging configurations to B-Scada StatusEnterprise installations.

## Package Components

| File | Purpose |
| --- | --- |
| `getadmin-install.vbs` | UAC wrapper. Request admin privileges, trigger `install.cmd` |
| `install.cmd` | Process termination, service management, file deployment script |
| `Fsdashboard/FSHelper.Log.config` | `log4net` runtime log configuration for `FSHelper` |

## Deployment Flow

```mermaid
flowchart TD
    A[Launch getadmin-install.vbs] --> B[Elevate install.cmd via runas]
    B --> C[Set Target Path: default or CLI arg]
    C --> D[Kill UI & Designer Tools]
    D --> E[Stop Services: StatusDataConnector & StatusEnterpriseServer]
    E --> F[Force kill lingering server processes]
    F --> G[xcopy FsDashboard to Install Folder]
    G --> H[Start Services: StatusDataConnector & StatusEnterpriseServer]
```

### Installation Steps (`install.cmd`)

1. **Target Directory Resolution**:
   - Default: `C:\Program Files\B-Scada\StatusEnterprise`
   - Override: CLI argument `%1`
   - Fallback: Prompt user input if path missing

2. **Process Termination**:
   - Loops `taskkill /F /IM` on `Status.DataConnector.Configuration.exe`
   - Loops `taskkill /F /IM` on `status.datamodel.datamodeldesigner.exe`

3. **Service Shutdown**:
   - `net stop StatusDataConnector`
   - Loops `taskkill /F /IM Status.DataConnector.Server.exe` with 5s timeout until dead
   - `net stop StatusEnterpriseServer`
   - Loops `taskkill /F /IM StatusEnterpriseServer.exe` with 5s timeout until dead

4. **File Copy**:
   - Executes `xcopy /E /Y /I ".\FsDashboard" <installFolder>`

5. **Service Startup**:
   - `net start StatusDataConnector`
   - `net start StatusEnterpriseServer`

## Logging Configuration (`FSHelper.Log.config`)

Configures `log4net` for `FSHelper` module inside `FsDashboard`.

* **Root Level**: `DEBUG`
* **Locking Model**: `FileAppender+MinimalLock` (allows multi-process log access)
* **File Rotation**: `Composite` (size + date), max size `2MB`, max `2` backups

### Appenders

| Appender | Target | Log Level Filter | Layout Pattern |
| --- | --- | --- | --- |
| `Console` | StdOut | `INFO` to `FATAL` | `[%date] %5level [%thread] - %message%newline` |
| `RollingError` | `Logs\FSHelper_Error_MMdd.log` | `ERROR` to `FATAL` | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` |
| `RollingInfo` | `Logs\FSHelper_Info_dd.log` | `INFO` to `FATAL` | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` |
| `RollingDebug` | `Logs\FSHelper_Debug_dd.log` | `DEBUG` to `FATAL` | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` |
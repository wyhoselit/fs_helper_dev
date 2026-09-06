# Release.Packages — FsWebProvider-4.1

# Release.Packages — FsWebProvider-4.1

Deployment package for FsWebProvider 4.1 / FsDashboard extension into B-Scada StatusEnterprise platform.

```mermaid
flowchart TD
    VBS[getadmin-install.vbs] -->|Elevate via runas| CMD[install.cmd]
    CMD -->|Kill GUI tools| K1[Configuration & Designer EXEs]
    CMD -->|Stop Services & Kill Processes| S1[StatusDataConnector / StatusEnterpriseServer]
    CMD -->|xcopy ./FsDashboard| DST[Target Directory]
    CMD -->|Start Services| S2[StatusDataConnector / StatusEnterpriseServer]
    DST -.->|Configures runtime logging| LOG[FSHelper.Log.config]
```

## Files & Components

### `getadmin-install.vbs`
VBScript entry point. Requests UAC privilege elevation.

* Uses `Shell.Application` with `"runas"` verb.
* Executes `install.cmd` in current script directory with administrator privileges.

### `install.cmd`
Deployment automation batch script.

* **Target Directory Resolution**:
  * Default: `C:\Program Files\B-Scada\StatusEnterprise`
  * CLI parameter: `%1` override
  * Fallback: Prompt user if directory not found
* **Process Termination**:
  * Scans `tasklist`, forces termination via `taskkill /F /IM`:
    * `Status.DataConnector.Configuration.exe`
    * `status.datamodel.datamodeldesigner.exe`
* **Service Teardown**:
  * Stops `StatusDataConnector` via `net stop`. Loops `taskkill` on `Status.DataConnector.Server.exe` until closed.
  * Stops `StatusEnterpriseServer` via `net stop`. Loops `taskkill` on `StatusEnterpriseServer.exe` until closed.
* **Payload Copy**:
  * Executes `xcopy /E /Y /I ".\FsDashboard" %installFolder%`.
  * Loops on error until user confirms retry.
* **Service Restart**:
  * Starts `StatusDataConnector` via `net start`.
  * Starts `StatusEnterpriseServer` via `net start`.

### `Fsdashboard/FSHelper.Log.config`
log4net logging configuration deployed to target directory.

* **Root Log Level**: `DEBUG`
* **Appenders Configured**:

| Appender | Target | Log Levels | Rolling Policy | Retention / Size | Pattern |
|---|---|---|---|---|---|
| `Console` | Console output | `INFO` - `FATAL` | None | None | `[%date] %5level [%thread] - %message%newline` |
| `RollingError` | `Logs\FSHelper_Error_MMdd.log` | `ERROR` - `FATAL` | Composite | 2MB, 2 backups | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` |
| `RollingInfo` | `Logs\FSHelper_Info_dd.log` | `INFO` - `FATAL` | Composite | 2MB, 2 backups | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` |
| `RollingDebug` | `Logs\FSHelper_Debug_dd.log` | `DEBUG` - `FATAL` | Composite | 2MB, 2 backups | `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline` |

* Locking model across all rolling file appenders: `log4net.Appender.FileAppender+MinimalLock`.

## Installation Usage

Run elevated via wrapper:
```cmd
cscript //nologo getadmin-install.vbs
```

Run directly from administrative Command Prompt with custom path:
```cmd
install.cmd "D:\CustomPath\StatusEnterprise"
```
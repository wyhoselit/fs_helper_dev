# Other — Release.Packages-FsWebProvider-5.3

# FsWebProvider-5.3

Deploy `FsDashboard` to `StatusEnterprise` installation directory.

## Installation Flow

`getadmin-install.vbs` $\rightarrow$ `install.cmd` $\rightarrow$ File Copy $\rightarrow$ Service Restart.

### Execution Steps
1. **Privilege Escalation**: `getadmin-install.vbs` trigger `runas` to execute `install.cmd` with admin rights.
2. **Process Termination**: `install.cmd` kill following processes to unlock files:
   - `Status.DataConnector.Configuration.exe`
   - `status.datamodel.datamodeldesigner.exe`
   - `Status.DataConnector.Server.exe`
   - `StatusEnterpriseServer.exe`
3. **Service Stop**: Stop `StatusDataConnector` and `StatusEnterpriseServer` Windows services.
4. **Deployment**: `xcopy` contents of `.\FsDashboard` to `%installFolder%` (Default: `C:\Program Files\B-Scada\StatusEnterprise`).
5. **Service Recovery**: Start `StatusDataConnector` and `StatusEnterpriseServer`.

## Logging Configuration

`FSHelper.Log.config` define `log4net` behavior.

### Appenders
| Name | Target | Filter | Pattern |
| :--- | :--- | :--- | :--- |
| `Console` | StdOut | INFO $\rightarrow$ FATAL | `[%date] %5level [%thread] - %message` |
| `RollingError` | `Logs\.log` | ERROR $\rightarrow$ FATAL | `[%date] [%thread](%file:%line) [%5level] %logger - %message` |
| `RollingInfo` | `Logs\.log` | INFO $\rightarrow$ FATAL | `[%date] [%thread](%file:%line) [%5level] %logger - %message` |
| `RollingDebug` | `Logs\.log` | DEBUG $\rightarrow$ FATAL | `[%date] [%thread](%file:%line) [%5level] %logger - %message` |

**Root Level**: `DEBUG`. All appenders active.
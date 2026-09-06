# Other — Release.Packages-FsWebProvider-4.1

# Module: FsWebProvider-4.1

## Purpose
Automate deployment of FsDashboard components into B-Scada StatusEnterprise environment. Manages service lifecycle and file synchronization.

## Components

### 1. Installation Script (`install.cmd`)
Orchestrates deployment sequence:
1. **Environment Check**: Validates target directory (`C:\Program Files\B-Scada\StatusEnterprise` default).
2. **Process Termination**: Force-kills `Status.DataConnector.Configuration.exe`, `status.datamodel.datamodeldesigner.exe`, and `Status.DataConnector.Server.exe`.
3. **Service Control**: Stops `StatusDataConnector` and `StatusEnterpriseServer` services.
4. **File Sync**: Uses `xcopy` to deploy `FsDashboard` directory contents.
5. **Service Recovery**: Restarts services post-deployment.

### 2. Elevation Wrapper (`getadmin-install.vbs`)
Triggers `install.cmd` with administrative privileges via `Shell.Application` `runas` verb. Required for service control and file system access in `Program Files`.

### 3. Logging Configuration (`FSHelper.Log.config`)
`log4net` configuration for FsDashboard.
* **Appenders**:
    * `Console`: INFO to FATAL.
    * `RollingError`: ERROR to FATAL.
    * `RollingInfo`: INFO to FATAL.
    * `RollingDebug`: DEBUG to FATAL.
* **Policy**: Composite rolling (size 2MB, date-based). Minimal locking for file access.

## Deployment Flow

```mermaid
graph TD
    A[getadmin-install.vbs] --> B[install.cmd]
    B --> C{Stop Processes}
    C --> D[Stop Services]
    D --> E[xcopy Files]
    E --> F[Start Services]
```

## Usage
Run `getadmin-install.vbs` as Administrator. Script prompts for target directory if default path is invalid. Ensure `FsDashboard` folder exists in the same directory as `install.cmd`.
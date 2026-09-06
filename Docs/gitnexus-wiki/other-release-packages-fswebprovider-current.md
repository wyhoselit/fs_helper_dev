# Other — Release.Packages-FsWebProvider-current

Other — Release.Packages-FsWebProvider-current

Purpose  
Automate install/update of FsDashboard for StatusEnterprise system. Handles service stop/start, process kill, file copy. Ensures clean deployment with minimal manual steps.

Components

1. FSHelper.Log.config  
Log4net config for FsDashboard logging.  
- Console appender: logs INFO+ to console.  
- RollingError appender: logs ERROR+ to rolling file, includes file/line info.  
- RollingInfo appender: logs INFO+ to rolling file.  
- RollingDebug appender: logs DEBUG+ to rolling file.  
- Root logger: DEBUG level, all appenders active.  
No code dependency outside log4net. Used by FsDashboard at runtime.

2. getadmin-install.vbs  
VBScript to elevate install.cmd to admin.  
- Finds script directory.  
- Runs install.cmd as administrator via UAC prompt.  
No logic for install itself; only privilege escalation.

3. install.cmd  
Main install/update script.  
- Detects/sets install folder (default: C:\Program Files\B-Scada\StatusEnterprise).  
- Prompts for folder if not found.  
- Kills running Status.DataConnector.Configuration.exe and status.datamodel.datamodeldesigner.exe processes.  
- Stops StatusDataConnector and StatusEnterpriseServer Windows services.  
- Kills any remaining Status.DataConnector.Server.exe and StatusEnterpriseServer.exe processes (with retry loop).  
- Copies FsDashboard folder to install folder (xcopy, retries on error).  
- Restarts StatusDataConnector and StatusEnterpriseServer services.  
- Prompts user to check service status.

How It Works

1. User runs getadmin-install.vbs (double-click).  
2. Script launches install.cmd as admin.  
3. install.cmd ensures all relevant StatusEnterprise processes/services are stopped.  
4. FsDashboard files copied to install folder.  
5. Services restarted.  
6. User verifies services running.

Connections

- No direct code integration; operates at deployment/ops layer.
- FsDashboard uses FSHelper.Log.config for logging.
- No runtime dependency on these scripts/configs after install.

Mermaid Diagram

```mermaid
flowchart TD
    A[User] --> B[getadmin-install.vbs]
    B --> C[install.cmd (admin)]
    C --> D[Stop/Kill Services & Processes]
    D --> E[Copy FsDashboard Files]
    E --> F[Restart Services]
    F --> G[User Verifies]
```

Notes

- No code execution or API calls; all process/service/file operations via shell.
- No rollback logic; manual intervention needed on failure.
- No version check or backup; overwrites existing files.
- Logging config only used by FsDashboard app, not scripts.

Security

- install.cmd must run as admin (writes to Program Files, stops services).
- getadmin-install.vbs triggers UAC prompt.

Usage

1. Place FsDashboard folder, scripts, and config in same directory.
2. Double-click getadmin-install.vbs.
3. Follow prompts in console.

Troubleshooting

- If install folder not found, enter correct path when prompted.
- If file copy fails, script retries after pause.
- If services do not start, check Windows Event Viewer.

No code changes needed for normal deployment. Edit FSHelper.Log.config only to adjust logging behavior.
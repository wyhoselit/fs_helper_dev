# Other — Release.Packages-FsWebProvider-4.2

# FsWebProvider 4.2 — Installation Package

## Purpose

This module provides the installation infrastructure for FsDashboard, a web-based dashboard component of Status Enterprise. It handles service management, file deployment, and logging configuration for the FsDashboard helper processes.

The package consists of three components:

- **install.cmd** — Main installation script that stops services, deploys files, and restarts services
- **getadmin-install.vbs** — UAC elevation wrapper for running install.cmd with administrator privileges
- **FSHelper.Log.config** — log4net configuration for FsDashboard helper logging

---

## Installation Workflow

The installation process ensures Status Enterprise services are fully stopped before copying files, then restarts them after deployment.

```mermaid
flowchart TD
    A[Run getadmin-install.vbs] --> B[UAC Elevation Prompt]
    B --> C[install.cmd executes]
    C --> D{DataConnector Config running?}
    D -->|Yes| E[Kill process]
    E --> D
    D -->|No| F{DataModel Designer running?}
    F -->|Yes| G[Kill process]
    G --> F
    F -->|No| H[Stop StatusDataConnector service]
    H --> I[Stop StatusEnterpriseServer service]
    I --> J[xcopy FsDashboard to install folder]
    J --> K[Start StatusDataConnector]
    K --> L[Start StatusEnterpriseServer]
```

---

## install.cmd

### Parameters

| Parameter | Description |
|-----------|-------------|
| `%1` (optional) | Custom installation folder. Defaults to `C:\Program Files\B-Scada\StatusEnterprise` |

### Process Details

**Service Shutdown Sequence**

1. Force-kills `Status.DataConnector.Configuration.exe` if running
2. Force-kills `status.datamodel.datamodeldesigner.exe` if running
3. Stops `StatusDataConnector` Windows service
4. Force-kills `Status.DataConnector.Server.exe` if still running (5-second retry loop)
5. Stops `StatusEnterpriseServer` Windows service
6. Force-kills `StatusEnterpriseServer.exe` if still running (5-second retry loop)

**File Deployment**

Uses `xcopy /E /Y /I` to recursively copy the `.\FsDashboard` directory to the installation folder. If copy fails, the script pauses and retries.

**Service Startup**

Starts services in order: `StatusDataConnector`, then `StatusEnterpriseServer`.

### Exit Points

- If installation folder doesn't exist, prompts user for manual input
- Copy failures trigger a retry loop with pause

---

## getadmin-install.vbs

A VBScript wrapper that triggers UAC elevation. It locates `install.cmd` in the same directory as the script and executes it with `runas` to request administrator privileges.

**Usage**: Double-click `getadmin-install.vbs` to run the installer with elevation prompt.

---

## FSHelper.Log.config

log4net configuration defining three appenders for FsDashboard helper logging.

### Appenders

| Appender | Type | Levels | File Pattern | Max Size | Backups |
|----------|------|--------|--------------|----------|---------|
| Console | ConsoleAppender | INFO–FATAL | — | — | — |
| RollingError | RollingFileAppender | ERROR–FATAL | `FSHelper_Error_MMdd.log` | 2MB | 2 |
| RollingInfo | RollingFileAppender | INFO–FATAL | `FSHelper_Info_dd.log` | 2MB | 2 |
| RollingDebug | RollingFileAppender | DEBUG–FATAL | `FSHelper_Debug_dd.log` | 2MB | 2 |

### Log Location

All log files are written to `Logs\.log` relative to the application working directory. The actual filenames are determined by the `datePattern` configuration (e.g., `FSHelper_Debug_10.log` for the 10th day).

### Log Format

```
[%date] [%thread](%file:%line) [%5level] %logger - %message%newline
```

Includes timestamp, thread ID, source file and line number, log level, logger name, and message.

### Root Logger

Configured at `DEBUG` level, forwarding to all four appenders.

---

## File Structure

```
FsWebProvider-4.2/
├── getadmin-install.vbs    # UAC elevation wrapper
├── install.cmd             # Main installation script
└── FsDashboard/
    └── FSHelper.Log.config # log4net configuration
```

---

## Dependencies

- Windows services: `StatusDataConnector`, `StatusEnterpriseServer`
- Processes: `Status.DataConnector.Configuration.exe`, `status.datamodel.datamodeldesigner.exe`, `Status.DataConnector.Server.exe`, `StatusEnterpriseServer.exe`
- log4net (referenced in FSHelper.Log.config)
- Administrator privileges (required for service control and Program Files writes)
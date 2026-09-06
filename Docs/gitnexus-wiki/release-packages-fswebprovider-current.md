# Release.Packages — FsWebProvider-current

# Release.Packages — FsWebProvider-current

## Purpose

Deployment package for FsWebProvider. Contains installation scripts and logging configuration for FsDashboard deployment.

## Components

### Logging Configuration
**File:** `Fsdashboard/FSHelper.Log.config`

Log4net configuration with four appenders:
- **Console** — INFO to FATAL level, console output
- **RollingError** — ERROR to FATAL level, rolling file `Logs\.log`
- **RollingInfo** — INFO to FATAL level, rolling file `Logs\.log`  
- **RollingDebug** — DEBUG to FATAL level, rolling file `Logs\.log`

All rolling appenders: 2MB max size, 2 backups, composite rolling style, minimal locking.

### Installation Scripts

**File:** `getadmin-install.vbs`
- Elevates to administrator privileges
- Executes `install.cmd` with runas

**File:** `install.cmd`
- Prompts for install folder (default: `C:\Program Files\B-Scada\StatusEnterprise`)
- Stops services in order:
  1. `Status.DataConnector.Configuration.exe`
  2. `status.datamodel.datamodeldesigner.exe`
  3. `Status.DataConnector.Server.exe`
  4. `StatusEnterpriseServer.exe`
- Copies `FsDashboard` folder to install location
- Restarts services in reverse order

## Execution Flow

```
getadmin-install.vbs
    ↓ (elevate)
install.cmd
    ↓ (validate folder)
Stop services → Copy files → Start services
```

## Integration

No internal or external code calls. Standalone deployment package.
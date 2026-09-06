# Release.Packages

# Release.Packages

Module contains deployable runtime packages, web applications, library configurations, and target installers for Foreshow ecosystem.

```mermaid
graph TD
    subgraph WebApps [Web Layer - FsWebApp]
        FsWebApp[FsWebApp Core]
        FsWebAppElk[FsWebApp.Elk]
        FsWebAppFpg[FsWebApp.Fpg]
        FsWebAppTstarTel[FsWebApp.TstarTel]
        FsWebAppTwm[FsWebApp.Twm]
    end

    subgraph Libraries [Data & Logging - FsLibs]
        FsLibsRepo[FsLibs.Repository / FsLibs.Repo.SQLite]
        FsLibsScom[FsLibs.Scom.Repo / FsLibs.Status.Repository]
        FsLibsFet[FsLibs.Fet / FsLibs.Nagios / FsLibs.Communication]
    end

    subgraph Deployers [Platform Deployment - FsWebProvider]
        WP41[FsWebProvider-4.1]
        WP42[FsWebProvider-4.2]
        WP53[FsWebProvider-5.3]
        WPCur[FsWebProvider-current]
    end

    WebApps --> Libraries
    Deployers -->|Deploy FsDashboard & Configs| Target[B-Scada StatusEnterprise]
```

## Sub-Module Breakdown

### 1. Data Access & Helper Libraries (`FsLibs.*`)
Provide `log4net` logging definitions and Entity Framework 6 runtime data provider configurations for data backends.

* [FsLibs.Communication](fs-libs-communication.md): Communication layer packages.
* [FsLibs.Fet](fs-libs-fet.md): Log4net configurations for FET components.
* [FsLibs.Nagios](fs-libs-nagios.md): Logging configs for Nagios plugin execution.
* [FsLibs.Repo.SQLite](fs-libs-repo-sqlite.md): SQLite data provider and log settings.
* [FsLibs.Repository](fs-libs-repository.md): EF6 provider bindings for MySQL and SQLite.
* [FsLibs.Scom.Repo](fs-libs-scom-repo.md): SCOM repository log and assembly settings.
* [FsLibs.Status.Repository](fs-libs-status-repository.md): Multi-appender logging for Status repository components.

### 2. Web Application & Data Endpoints (`FsWebApp.*`)
Nancy framework web host, AngularJS dashboards, and monitoring API endpoints.

* [FsWebApp](fs-web-app.md): Core Nancy host, Razor views, and log appenders.
* [FsWebApp.Elk](fs-web-app-elk.md): Admin dashboard, charts, ELK logging pipeline.
* [FsWebApp.Fpg](fs-web-app-fpg.md): Performance endpoints under `/sdata/fpg/` (CSV/JSON).
* [FsWebApp.TstarTel](fs-web-app-tstartel.md): Telemetry endpoints under `/sdata/tstartel`.
* [FsWebApp.Twm](fs-web-app-twm.md): DCMS configuration panel and cached data feeds.

### 3. Deployment Packages (`FsWebProvider-*`)
Elevation wrappers (`getadmin-install.vbs`) and scripts (`install.cmd`) managing process termination, service control, and file distribution into B-Scada StatusEnterprise installations.

* [FsWebProvider-4.1](fs-web-provider-4-1.md): Deployment scripts for StatusEnterprise 4.1.
* [FsWebProvider-4.2](fs-web-provider-4-2.md): Deployment scripts for StatusEnterprise 4.2.
* [FsWebProvider-5.3](fs-web-provider-5-3.md): Deployment scripts for StatusEnterprise 5.3.
* [FsWebProvider-current](fs-web-provider-current.md): Active release deployment target.

## Key Workflows

### Data Ingestion and API Exposition
1. EF6 runtime providers in `FsLibs.Repository` / `FsLibs.Repo.SQLite` map data sources.
2. `FsLibs.Scom.Repo` and `FsLibs.Status.Repository` handle domain monitoring objects.
3. Web endpoints in `FsWebApp.Fpg`, `FsWebApp.TstarTel`, `FsWebApp.Twm` serialize metrics to JSON/CSV for consumers.

### Platform Extension Installation
1. Administrator executes `getadmin-install.vbs` from appropriate `FsWebProvider-*` directory.
2. Script elevates `install.cmd` via Windows `runas`.
3. Installer stops `StatusDataConnector` and `StatusEnterpriseServer` Windows services, kills UI designer processes, deploys `FsDashboard` files with `FSHelper.Log.config`, and restarts services.
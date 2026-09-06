# fs_helper_dev — Wiki

# fs_helper_dev

Monitoring telemetry system. Collects data from SCOM, Nagios, NetIQ. Displays on dashboard.

```mermaid
graph TD
    UI[Web Application] --> Engine[Web Dashboard Engine]
    Engine --> Connectors[Connector Framework]
    Connectors --> DAL[Data Access Layer]
    DAL --> DB[(External DBs/APIs)]
    FET[FET Log Processing] --> Status[Status Monitoring]
    Status --> DAL
    Engine --> Comm[Communication Services]
    Config[Configuration] --> Engine
```

### Architecture

[Web Application](web-application.md) and [Web Application Modules](web-application-modules.md) handle UI via NancyFX and Razor. [Web Dashboard Engine](web-dashboard-engine.md) transforms API data for views. 

[Connector Framework](connector-framework.md) and [Foreshow.Connector](foreshow-connector.md) bridge monitoring sources. [Data Access Layer](data-access-layer.md) manages EF DbContext and connections. [Configuration](configuration.md) defines OPC UA type system for Top N views.

[FET Log Processing](fet-log-processing.md) ingests CSV logs. Data flows to [Status Monitoring](status-monitoring.md) for time-series storage and simulation.

[Communication Services](communication-services.md) handles SMS, Email, XMPP. [Open Source Libraries](open-source-libraries.md) provide low-level encoding and XMPP tools.

### Setup

Run `fsWebAppInstall.cmd` per [Installation](installation.md) guide.

### Validation

Run [Tests](tests.md) to verify FET processing and general helpers.
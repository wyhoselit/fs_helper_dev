# Other — Release.Packages-FsLibs.Communication

# Release.Packages-FsLibs.Communication Module

## Purpose

Configuration files for Foreshow.Helper.Communication library. Provides logging infrastructure and service endpoint configuration.

## Key Components

### FSHelper.Log.config

log4net configuration with 4 appenders:

| Appender | Output | Level Filter |
|----------|--------|--------------|
| Console | stdout | INFO-FATAL |
| RollingError | Logs/FSHelper_Error_MMdd.log | ERROR-FATAL |
| RollingInfo | Logs/FSHelper_Info_dd.log | INFO-FATAL |
| RollingDebug | Logs/FSHelper_Debug_dd.log | DEBUG-FATAL |

**Pattern layout**: `[%date] [%thread](%file:%line) [%5level] %logger - %message%newline`

**Rolling policy**: 2MB max size, 2 backups, composite style

### Foreshow.Helper.Communication.dll.config

- .NET Framework 4.5.2 runtime
- Assembly probing path: `FSLibs`
- Service endpoint: `http://api.every8d.com/API21/SOAP/SMS.asmx`

## Architecture

```
┌─────────────────┐
│  Communication  │
│     Library     │
└────────┬────────┘
         │
┌────────▼────────┐
│     Settings    │
│  (every8d API)  │
└────────┬────────┘
         │
┌────────▼────────┐
│     Logging     │
│  (log4net)      │
└─────────────────┘
```

## Usage

1. Configure log4net in application startup:
```csharp
log4net.Config.XmlConfigurator.Configure();
```

2. Access service endpoint via settings:
```csharp
var endpoint = Properties.Settings.Default.Foreshow_Helper_Communication_Every8dService_SMS;
```

3. Log messages:
```csharp
log4net.LogManager.GetLogger(typeof(ClassName)).Info("message");
```

## Dependencies

- log4net
- System.Configuration
- .NET Framework 4.5.2
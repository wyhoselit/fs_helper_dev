# Release.Packages — FsLibs.Fet

# Release.Packages — FsLibs.Fet

## Purpose
Configures log4net for FsLibs.Fet. Defines console and file appenders with level filters. Initialized at application startup.

## Configuration File
- Path: Release.Packages/FsLibs.Fet/FSHelper.Log.config
- XML schema: log4net configuration

## Appenders
- Console: type ConsoleAppender. Pattern: [%date] %5level [%thread] - %message. Level range INFO..FATAL.
- RollingError: type RollingFileAppender. Date pattern: 'FSHelper_Error'_yyyyMMdd. Level range ERROR..FATAL.
- RollingFile: type RollingFileAppender. Date pattern: 'FSHelper'_yyyyMMdd. Level range DEBUG..WARN.

## Filters
Each appender includes LevelRangeFilter element restricting output per level range.

## Root Logger
- Level: INFO
- Appender references: Console, RollingError, RollingFile

## Integration
Config loaded by log4net.XmlConfigurator.Configure() at assembly start. No runtime code dependencies.

%%{init: {'theme': 'base'}}%%
graph LR
    config[FSHelper.Log.config] --> root[Root: level=INFO]
    root --> console[Appender: Console]
    root --> error[Appender: RollingError]
    root --> file[Appender: RollingFile]
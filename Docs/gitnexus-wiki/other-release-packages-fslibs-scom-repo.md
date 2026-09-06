# Other — Release.Packages-FsLibs.Scom.Repo

Other — Release.Packages-FsLibs.Scom.Repo

Purpose  
Logging configuration for FSHelper.Scom.Repository. Centralizes log output format, log levels, and log destinations. No code logic; configures log4net for .NET applications using this repo.

Key Components

FSHelper.Log.config  
- XML config for log4net.  
- Defines two appenders: Console, RollingFile.  
- Sets log level to DEBUG (captures all logs DEBUG and above).  
- Console appender: outputs to stdout, filters logs from INFO to FATAL.  
- RollingFile appender: writes logs to rotating files, max 2MB per file, keeps 2 backups, includes file name and line number in log output.

Appender Details

Console Appender  
- Type: log4net.Appender.ConsoleAppender  
- Layout: PatternLayout  
  - Format: [date] [level] [thread] - message  
- Level filter: INFO to FATAL (DEBUG logs not shown in console)

RollingFile Appender  
- Type: log4net.Appender.RollingFileAppender  
- File: Logs\.log (date pattern appended)  
- Rolling: Composite (rolls by size and date)  
- Max file size: 2MB  
- Max backups: 2  
- Layout: PatternLayout  
  - Format: [date] [thread](file:line) [level] logger - message  
- Locking: MinimalLock (safe for multi-process)

Root Logger  
- Level: DEBUG  
- Appenders: Console, RollingFile

How It Works  
- Application loads FSHelper.Log.config at startup (log4net convention).  
- All logs at DEBUG or higher written to RollingFile.  
- Only INFO and above shown in console.  
- Log files rotate after 2MB or daily, keep 2 old files.

Integration  
- No code in this module.  
- Consumed by FSHelper.Scom.Repository.dll and any .NET app referencing it.  
- No runtime dependencies beyond log4net.

Connections  
- No internal or outgoing calls.  
- No execution flows.  
- Pure configuration.

Diagram not needed — config only, no runtime flow.

Usage  
- Place FSHelper.Log.config in application directory.  
- Ensure log4net is initialized to read this config.  
- Logs appear in console and Logs\ directory.

Security  
- Log files may contain sensitive info. Secure Logs\ directory as needed.

No code to extend or test. Change log level or patterns by editing XML.
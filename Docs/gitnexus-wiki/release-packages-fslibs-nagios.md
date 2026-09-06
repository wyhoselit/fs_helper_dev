# Release.Packages — FsLibs.Nagios

FSHelper.Nagios — logging config only. No code. No execution.

Used by Nagios plugins to log to console and rolling files.  
Logs go to `Logs/.log` with daily rotation. Max 2 backups, 2MB each.  
Console shows INFO–FATAL. File logs DEBUG–FATAL with file:line context.

Configuration file: `FSHelper.Log.config`  
No runtime behavior. No dependencies. No external calls.

→ skipped: actual plugin logic, add when Nagios checks need logging.  
→ skipped: log level tuning, add when debug volume exceeds 2MB/day.  
→ skipped: log ingestion pipeline, add when central logging required.
# Foreshow.Connector

Foreshow.Connector — empty stub. → skipped: connector logic, add when Foreshow needs to connect to external system.

[FsConnectorQuery](FsConnectorQuery.md) pulls data from NetIQ AppManager and SCOM DBs via SQL views. ASP middleware caches results in `CachedRecordset.inc`. Feeds UI.

[Scom.CodeFirst.Models](Scom.CodeFirst.Models.md) maps SCOM DB tables to C# entities via EF6. Exposes PerformanceCounter, ManagementPack, Task. Feeds `FSDashboard.Model`, `Foreshow.Helper.SCOM`, async modules.

Data flow:  
```mermaid
graph LR
    DB[(QDB/SCOM DB)] --> Views[SQL Views]
    Views --> ASP[ASP Middleware]
    ASP --> Cache[CachedRecordset.inc]
    Cache --> UI[JS Frontend]
    DB --> SCF[Scom.CodeFirst.Models]
    SCF --> FSD[FSDashboard.Model]
    SCF --> SCOM_SDK[Foreshow.Helper.SCOM]
```

No cross-module code. No shared execution. Only data pipelines.  
→ skipped: ORM-to-ASP integration, add when FSDashboard needs live SCOM entities.
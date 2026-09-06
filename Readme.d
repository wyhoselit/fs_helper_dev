# Foreshow Platform (`fs_helper_dev`)

企業級 .NET 維運監控與即時通訊平台。整合自研 XMPP 通訊協定疊代、非同步高吞吐量日誌遙測（FET）、異質維運監控系統（SCOM / Nagios）連線器，以及基於 Topshelf + NancyFx 的自託管輕量化儀表板服務。

---

## 專案亮點 (Resume Highlights)

* **自研 XMPP 即時通訊協定引擎 (`Sharp.Xmpp`)**
  * 實作核心 RFC 及 15+ 項 XEP 擴充協定（含 XEP-0004 Data Forms、XEP-0060 PubSub、XEP-0096 檔案傳輸等）。
  * 支援自訂 IQ Stanza 路由與非同步事件派送機制，提供高可靠度雙向即時通訊。

* **高吞吐量遙測日誌串流 (Foreshow Event Tracking, FET)**
  * 建構非阻塞式非同步日誌串流核心 (`RawAsyncEngine`) 與高效 CSV 記憶體對映機制。
  * 支援 `FetSocketTrap` 與 `FetSocketCount` 即時網路 Socket 流量指標監控與彙總分析。

* **微型自託管 Web 架構 (Micro-Web Architecture)**
  * 採用 **Topshelf** 封裝 Windows Service 生命週期管理，支援 Console 與 Daemon 模式無縫切換。
  * 結合 **NancyFx** 輕量 HTTP 框架，實作熱插拔 UI/API 模組與低延遲 RESTful 監控端點。

* **異質維運資料整合與本機快取 (Hybrid IT Connectors & Storage)**
  * 統一抽象化微軟 **SCOM (OpsMgr SQL)** 與 **Nagios (NDOUtils MySQL)** 維運資料來源。
  * 整合 **SQLite + Entity Framework 6** 本機快取層，提供斷線容錯與低延遲查詢能力。

---

## 系統架構

```mermaid
graph TD
    subgraph Presentation & API
        Dashboard["FsWebApp (NancyFx + Topshelf)"]
    end
    subgraph Core Engines
        Xmpp["Sharp.Xmpp (15+ XEPs)"]
        FET["Event Tracking (RawAsyncEngine)"]
        Storage["SQLite Local Cache (EF6)"]
    end
    subgraph External Connectors
        SCOM["SCOM Connector (SQL Server)"]
        Nagios["Nagios Connector (NDOUtils MySQL)"]
    end

    Dashboard --> Storage
    Dashboard --> FET
    Storage --> SCOM
    Storage --> Nagios
```

---

## 技術棧

* **核心語言 / 框架**: C# (.NET Framework 4.5+), Topshelf, NancyFx
* **網路與通訊協定**: XMPP (RFC 6120/6121, XEP Extensions), TCP Socket, RESTful API
* **資料存取與快取**: SQLite, Entity Framework 6, Dapper, SQL Server, MySQL
* **維運與監控系統**: Microsoft System Center Operations Manager (SCOM), Nagios Core / NDOUtils

---

## 快速開始

### 環境需求
* Visual Studio 2015+ / MSBuild
* .NET Framework 4.5+
* SQLite Runtime

### 建置專案
```cmd
nuget restore Foreshow.Helper\Foreshow.Helper.sln
msbuild Foreshow.Helper\Foreshow.Helper.sln /p:Configuration=Release

nuget restore FsWebApp\FsWebApp.ELK.sln
msbuild FsWebApp\FsWebApp.ELK.sln /p:Configuration=Release
```

### 啟動服務
```cmd
FsWebApp\WebApp\FsWeb.WebApp\bin\Release\FsWeb.WebApp.exe
```

---

## 核心模組對照

| 模組名稱 | 關鍵技術 / 元件 | 職責說明 |
| :--- | :--- | :--- |
| **`Sharp.Xmpp`** | XMPP RFCs, XEP Extensions | 自研即時通訊協定疊代與 IQ 擴充自訂路由 |
| **`FET (Event Tracking)`** | `RawAsyncEngine`, Socket Metrics | 非同步高吞吐量日誌解析與網路遙測統計 |
| **`FsWebApp`** | Topshelf, NancyFx | 自託管 Windows 服務與輕量化 Web 管理儀表板 |
| **`Foreshow.Connector`** | EF6, SQLite, SCOM, Nagios | 跨平台異質監控數據整合與本機快取層 |
# Architecture Documentation

## Overview
`fs_helper_dev` is a C#/.NET repository (7,663 files, 76,896 symbols, 300 indexed execution flows) organized into 81 functional modules. The codebase combines a XMPP communication library (Sharp.Xmpp with multiple XEP extensions), data persistence helpers (SQLite, Sdata, Socks5), monitoring integrations (Nagios, Scom, Windows), a sample dashboard application (AccountAtAGlance), and an aligned test surface (FET helpers + TrafficLog + LogStatus tests).

Top-level roots visible in the index:
- `Foreshow.Helper/` — XMPP stack, helpers, sample apps, SQLite repo, Nagios/Scom.
- `FsWebApp/Dashboard/` — Dashboard data providers (e.g. `StockQuoteDataProvider`).

## Functional Areas
Modules ranked by symbol count (top 20 of 81; cohesion shown where available):

| Module | Symbols | Cohesion | Role |
|---|---|---|---|
| Scripts | 498 | 69% | Client-side scripting libraries (e.g. jQuery-UI 1.8.17 via `AccountAtAGlance` sample). |
| Libs | 173 | 72% | Core library code shared across the project. |
| Im | 62 | 56% | Image / media helpers. |
| FSHelper.Repo.SqLite | 46 | 50% | SQLite-backed repository implementation. |
| Foreshow.Helper.FET | 45 | 64% | Foreshow Event Tracking (FET) helper. |
| Foreshow.Helpers.FET.Tests | 44 | 63% | Tests for the FET helper. |
| Dataforms | 43 | 64% | XEP-0004 DataForms types (`DataForm`, `DataField`, `FieldList`, `RequestForm`, `DataFormFactory`). |
| WinSetting | 42 | 70% | Windows-specific settings/configuration. |
| FET.TrafficLog.Tests | 41 | 80% | Traffic log tests for the FET helper. |
| SDK | 35 | 48% | SDK surface exposed to consumers. |
| UnitConversionLib | 35 | 83% | Numerical unit conversion utilities. |
| Socks5 | 35 | 76% | SOCKS5 proxy / network helper. |
| AccountAtAGlance.Repository | 32 | 93% | Repository for the AccountAtAGlance sample (security, markets, news). |
| Nagios | 32 | 85% | Nagios monitoring integration. |
| Sdata | 31 | 93% | SData serialization/repository helpers. |
| Client | 27 | 44% | Client-side wrappers. |
| Scom | 26 | 85% | System Center Operations Manager integration. |
| FET.LogStatus.Tests | 24 | 79% | Log status tests for the FET helper. |
| Windows | 23 | 75% | Windows-specific utilities. |
| ViewModel | 23 | 90% | MVVM view-models (high cohesion). |

Highest-cohesion clusters (`AccountAtAGlance.Repository`, `Sdata`, `ViewModel`, `Nagios`, `Scom`, `UnitConversionLib`, `Socks5`, `FET.TrafficLog.Tests`) are the most self-contained units and the safest blast radius for refactors.

## Key Execution Flows
The graph indexes 300 processes (top 50 visible); a clear majority are cross-community flows. Five representative flows trace the structural backbone of the system:

### 1. `OnStreamInitiationRequest → ToXmlElement` (XMPP SI file transfer)
XEP-0096 SI file transfer negotiates a stream method by parsing a feature-negotiation form and emitting it as XML.
1. `OnStreamInitiationRequest` — `Foreshow.Helper/Opensources/Sharp.Xmpp/Extensions/XEP-0096/SIFileTransfer.cs`
2. `SelectStreamMethod` — `Sharp.Xmpp/Extensions/XEP-0096/SIFileTransfer.cs`
3. `Parse` — `Sharp.Xmpp/Extensions/XEP-0020/FeatureNegotiation.cs`
4. `Create` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/DataFormFactory.cs`
5. `RequestForm` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/RequestForm.cs`
6. `DataForm` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/DataForm.cs`
7. `Add` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`
8. `ToXmlElement` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/DataField.cs`

### 2. `Register → GetFieldElements` (XEP-0077 In-Band Registration)
In-band registration builds and inspects a request form, then walks the `FieldList` to expose fields.
1. `Register` — `Sharp.Xmpp/Extensions/XEP-0077/InBandRegistration.cs`
2. `Create` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/DataFormFactory.cs`
3. `RequestForm` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/RequestForm.cs`
4. `DataForm` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/DataForm.cs`
5. `Add` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`
6. `Contains` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`
7. `GetFields` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`
8. `GetFieldElements` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`

### 3. `GetQuote → CreateRequest` (Dashboard data service)
Dashboard controller asks the repository for a security, then the stock engine initializes a timer and fires a quote request.
1. `GetQuote` — `Foreshow.Helper/Sample/AccountAtAGlance/AccountAtAGlance/Controllers/DataServiceController.cs`
2. `GetSecurity` — `Foreshow.Helper/Sample/AccountAtAGlance/AccountAtAGlance.Repository/SecurityRepository.cs`
3. `StockEngine` — `FsWebApp/Dashboard/Samples/Status.DataConnector.DataSources.StockQuoteDataProvider/Common/StockEngine.cs`
4. `Init` — `StockEngine.cs`
5. `InitializeTimer` — `StockEngine.cs`
6. `BeginGetQuote` — `StockEngine.cs`
7. `CreateRequest` — `StockEngine.cs`

### 4. `GetMarketIndexes → CreateRequest` (Dashboard data service)
Same async pipeline as `GetQuote`, but reaches the markets/news repository instead of securities.
1. `GetMarketIndexes` — `DataServiceController.cs`
2. `GetMarkets` — `AccountAtAGlance.Repository/MarketsAndNewsRepository.cs`
3. `StockEngine` — `StockEngine.cs`
4. `Init` — `StockEngine.cs`
5. `InitializeTimer` — `StockEngine.cs`
6. `BeginGetQuote` — `StockEngine.cs`
7. `CreateRequest` — `StockEngine.cs`

### 5. `InitiateStream → GetFieldElements` (XEP-0095 SOCKS5 stream initiation)
SOCKS5 bytestreams are initiated as a SI request, then field elements are extracted from the resulting form.
1. `InitiateStream` — `Sharp.Xmpp/Extensions/XEP-0095/StreamInitiation.cs`
2. `CreateSiElement` — `Sharp.Xmpp/Extensions/XEP-0095/StreamInitiation.cs`
3. `CreateFeatureElement` — `Sharp.Xmpp/Extensions/XEP-0095/StreamInitiation.cs`
4. `Add` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`
5. `Contains` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`
6. `GetFields` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`
7. `GetFieldElements` — `Sharp.Xmpp/Extensions/XEP-0004/Dataforms/FieldList.cs`

Combined signal: `Dataforms` (XEP-0004) is the convergence point for nearly every XMPP process — `FieldList` is the most-crossed symbol in the indexed graph.

## Architecture Diagram

```mermaid
graph TD
    subgraph SharpXmpp["Sharp.Xmpp (XMPP stack)"]
        XEP0096["XEP-0096 SIFileTransfer"]
        XEP0095["XEP-0095 StreamInitiation"]
        XEP0077["XEP-0077 InBandRegistration"]
        XEP0020["XEP-0020 FeatureNegotiation"]
    end

    subgraph Dataforms["Dataforms (XEP-0004)"]
        Factory["DataFormFactory"]
        Form["DataForm / RequestForm"]
        FieldList["FieldList"]
        Field["DataField"]
    end

    XEP0096 -->|"negotiate"| XEP0020
    XEP0097 -->|n/a| XEP0095
    XEP0095 -->|"build Si/fiature"| FieldList
    XEP0096 -->|"build Si/fiature"| FieldList
    XEP0077 -->|"build request"| FieldList
    Factory --> Form
    Form --> FieldList
    FieldList --> Field

    subgraph Monitor["Monitoring & OS"]
        Nagios["Nagios"]
        Scom["Scom"]
        Windows["Windows / WinSetting"]
    end

    subgraph DataSrc["Data sources"]
        Sqlite["FSHelper.Repo.SqLite"]
        Sdata["Sdata"]
        Repository["AccountAtAGlance.Repository"]
    end

    subgraph Dashboard["FsWebApp Dashboard"]
        Controller["DataServiceController"]
        StockEngine["StockQuoteDataProvider / StockEngine"]
    end

    Controller --> Repository
    Repository --> StockEngine
    Sqlite --> Repository
    Sdata --> Repository

    Nagios -.integration.-> Windows
    Scom -.integration.-> Windows

    subgraph Test["Test suites"]
        FETTests["Foreshow.Helpers.FET.Tests"]
        TrafficTests["FET.TrafficLog.Tests"]
        LogTests["FET.LogStatus.Tests"]
    end

    subgraph Shared["Shared libs"]
        Libs["Libs"]
        SDK["SDK"]
        Socks5["Socks5"]
        Unit["UnitConversionLib"]
        Im["Im"]
    end

    SharpXmpp --> Shared
    Monitor --> Shared
    Dashboard --> Shared
```

```mermaid
flowchart LR
    subgraph F1["flow 1: OnStreamInitiationRequest → ToXmlElement"]
        F1a["OnStreamInitiationRequest"] --> F1b["SelectStreamMethod"]
        F1b --> F1c["Parse FeatureNegotiation"]
        F1c --> F1d["DataFormFactory.Create"]
        F1d --> F1e["RequestForm/DataForm"]
        F1e --> F1f["FieldList.Add"]
        F1f --> F1g["DataField.ToXmlElement"]
    end

    subgraph F2["flow 2: Register → GetFieldElements"]
        F2a["Register"] --> F2b["DataFormFactory.Create"]
        F2b --> F2c["RequestForm/DataForm"]
        F2c --> F2d["FieldList.Add"]
        F2d --> F2e["FieldList.Contains"]
        F2e --> F2f["GetFields"]
        F2f --> F2g["GetFieldElements"]
    end

    subgraph F3["flow 3: GetQuote → CreateRequest"]
        F3a["DataServiceController.GetQuote"] --> F3b["SecurityRepository.GetSecurity"]
        F3b --> F3c["StockEngine"]
        F3c --> F3d["Init"]
        F3d --> F3e["InitializeTimer"]
        F3e --> F3f["BeginGetQuote"]
        F3f --> F3g["CreateRequest"]
    end

    subgraph F4["flow 4: GetMarketIndexes → CreateRequest"]
        F4a["DataServiceController.GetMarketIndexes"] --> F4b["MarketsAndNewsRepository.GetMarkets"]
        F4b --> F4c["StockEngine"]
        F4c --> F4d["CreateRequest"]
    end

    subgraph F5["flow 5: InitiateStream → GetFieldElements"]
        F5a["InitiateStream"] --> F5b["CreateSiElement"]
        F5b --> F5c["CreateFeatureElement"]
        F5c --> F5d["FieldList.Add"]
        F5d --> F5e["GetFieldElements"]
    end
```

## Notes
- 300 indexed processes; 50 visible above. Of those, the vast majority are `cross_community` (i.e. they cross module boundaries), confirming Sharp.Xmpp / Dataforms / Dashboard as the structural hubs.
- The most-crossed symbols cluster around `FieldList`, `DataForm`, and `StockEngine` — any change here should run `impact()` first.
- Test modules (`Foreshow.Helpers.FET.Tests`, `FET.TrafficLog.Tests`, `FET.LogStatus.Tests`) exhibit high cohesion (63–80%) and are isolated from the XMPP stack, so test-side changes have a narrow blast radius.

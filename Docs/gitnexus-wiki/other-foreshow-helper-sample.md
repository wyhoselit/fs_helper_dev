# Other — Foreshow.Helper-Sample

# Foreshow.Helper/Sample/AccountAtAGlance

## Purpose
Sample financial dashboard. Tracks brokerage accounts, market indices, and security quotes. Provides data persistence via Entity Framework and dependency injection via Unity.

## Architecture
Three-tier structure:
1. **Model**: POCO entities (`BrokerageAccount`, `Security`, `Order`, etc.).
2. **Repository**: Data access layer using `DbContext`. Implements `IAccountRepository`, `ISecurityRepository`, `IMarketsAndNewsRepository`.
3. **Web**: MVC controller layer consuming repositories.

```mermaid
graph TD
    Web[Web Controllers] --> Repo[Repository Layer]
    Repo --> EF[Entity Framework]
    Repo --> SE[StockEngine]
    EF --> DB[(SQL DB)]
    SE --> Google[Google Finance API]
```

## Key Components

### Data Access
* `AccountAtAGlance` (DbContext): Defines `DbSet` for all entities. Configures table mappings for TPH (Table-Per-Hierarchy) inheritance on `Security` (Stock/MutualFund).
* `RepositoryBase<C>`: Generic CRUD wrapper. Handles `DbContext` lifecycle and `OperationStatus` reporting.

### External Integration
* `StockEngine`: Fetches real-time market data.
    * `GetSecurityQuotes`: Parses XML from Google Finance.
    * `GetMarketQuotes`: Fetches index data (.DJI, .IXIC, .INX).

### Dependency Injection
* `ModelContainer`: Static Unity container configuration.
* `Bootstrapper`: Registers MVC controllers with Unity.

## Data Flow
1. **Request**: Controller calls `Repository` method.
2. **Fetch**: Repository checks `LocalDataOnly` setting.
    * If `false`: `StockEngine` pulls fresh data from Google.
    * If `true`: Queries local `DbContext`.
3. **Update**: `AccountRepository.UpdateAccount` forces `SecurityRepository.UpdateSecurities` to sync prices before calculating account totals.
4. **Response**: Returns domain models to View.

## Configuration
* `App.config` / `Web.config`:
    * `LocalDataOnly` (bool): Toggle between live API calls and local DB state.
    * `entityFramework`: Configures `LocalDbConnectionFactory`.

## Security & Error Handling
* `OperationStatus`: Standardized response object for all repository operations. Captures `Exception` details, `RecordsAffected`, and success state.
* `TransactionScope`: Used in `RefreshAccountsData` and `InsertMarketData` to ensure atomic DB updates.
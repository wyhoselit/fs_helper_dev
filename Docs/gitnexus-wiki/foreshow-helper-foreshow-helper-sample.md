# Foreshow.Helper — Foreshow.Helper-Sample

# Foreshow.Helper — Foreshow.Helper-Sample Module Documentation

## Overview

The **Foreshow.Helper-Sample** module implements a financial dashboard application demonstrating account management, market data visualization, and data persistence patterns. It consists of three projects forming a layered architecture:

- **AccountAtAGlance.Model**: Domain entities and data structures
- **AccountAtAGlance.Repository**: Data access layer with Entity Framework
- **AccountAtAGlance**: MVC web application with UI and controllers

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    AccountAtAGlance                        │
│  ┌─────────────┐  ┌─────────────┐  ┌──────────────┐        │
│  │ Controllers │  │   Views     │  │   Scripts    │        │
│  └─────────────┘  └─────────────┘  └──────────────┘        │
├─────────────────────────────────────────────────────────────┤
│                 AccountAtAGlance.Repository                  │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────┐ │
│  │ IAccountRepo    │  │ ISecurityRepo   │  │ MarketsRepo │ │
│  │ AccountRepo     │  │ SecurityRepo    │  │ MarketsAnd  │ │
│  │ RepositoryBase  │  │ StockEngine     │  │ NewsRepo    │ │
│  └─────────────────┘  └─────────────────┘  └─────────────┘ │
├─────────────────────────────────────────────────────────────┤
│                   AccountAtAGlance.Model                   │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐         │
│  │  Brokerage  │  │  Customer   │  │   Order     │         │
│  │   Account   │  │             │  │             │         │
│  └─────────────┘  └─────────────┘  └─────────────┘         │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐         │
│  │  Security   │  │   Position  │  │ MarketIndex │         │
│  │ (abstract)  │  │             │  │             │         │
│  └─────────────┘  └─────────────┘  └─────────────┘         │
└─────────────────────────────────────────────────────────────┘
```

## Key Components

### Model Layer (`AccountAtAGlance.Model`)

**Core Entities:**

| Class | Purpose |
|-------|---------|
| `BrokerageAccount` | Financial account with positions, orders, cash totals |
| `Customer` | Client information with account relationships |
| `Security` (abstract) | Base class for financial instruments |
| `Stock` | Equity security with exchange, volume, market cap |
| `MutualFund` | Security with Morningstar rating |
| `Position` | Holding linking account to security with share count |
| `Order` | Buy/sell transaction record |
| `MarketIndex` | Market benchmark (DOW, NASDAQ, SP500) |
| `DataPoint` | Time-series price data for charts |
| `WatchList` | User-defined security collection |

**Infrastructure:**
- `OperationStatus`: Result object with success flag, message, exception details
- `ModelContainer`: Unity DI container for repository registration

### Repository Layer (`AccountAtAGlance.Repository`)

**Interfaces:**
- `IAccountRepository`: Account/customer retrieval operations
- `ISecurityRepository`: Security quote management
- `IMarketsAndNewsRepository`: Market data and news retrieval

**Implementations:**
- `AccountRepository`: Account CRUD with position calculations
- `SecurityRepository`: Security data persistence and updates
- `MarketsAndNewsRepository`: Market index aggregation and news

**Base Class:**
- `RepositoryBase<TContext>`: Generic EF repository with CRUD operations

**Helpers:**
- `StockEngine`: HTTP client for Google Finance API (deprecated endpoint)
- `DataSimulator`: Generates synthetic price data points for visualization

### Web Layer (`AccountAtAGlance`)

**Controllers:**
- `HomeController`: Main dashboard
- `DataServiceController`: API endpoints for AJAX calls
- `UpdateController`: Data refresh operations

**Key Endpoints:**
```
GET /Home/Index          → Dashboard view
GET /DataService/GetQuote?symbol=XYZ  → Security data
GET /DataService/GetMarketIndexes     → Market summary
GET /DataService/GetNews              → News headlines
POST /Update/RefreshData                → Database refresh
```

## Data Flow

### Account Retrieval Flow
```
Request → DataServiceController.GetQuote(symbol)
       → SecurityRepository.GetSecurity(symbol)
       → StockEngine.GetSecurityQuotes(symbol) [external API]
       → DataContext.Securities.Add()
       → RepositoryBase.Save()
       → Return Security with DataPoints
```

### Market Data Flow
```
Request → DataServiceController.GetMarketIndexes()
       → MarketsAndNewsRepository.GetMarkets()
       → StockEngine.GetMarketQuotes([".DJI", ".IXIC", ".INX"])
       → BuildMarketQuotes() → DataSimulator.GetDataPoints()
       → Return MarketQuotes with DataPoint lists
```

### Account Refresh Flow
```
POST /Update/RefreshData
       → AccountRepository.RefreshAccountsData()
       → TransactionScope
       → DeleteAccounts() [stored proc]
       → Create new Customer + BrokerageAccounts
       → SaveChanges()
       → ts.Complete()
```

## Database Schema

**Entity Framework Code First** with `AccountAtAGlance` DbContext:

```csharp
// Key tables
BrokerageAccounts: Id, AccountNumber, AccountTitle, Total, CashTotal, PositionsTotal
Customers: Id, FirstName, LastName, CustomerCode
Securities: Id, Symbol, Last, Change, PercentChange, Company
Stocks: Id (FK to Securities), ExchangeId, DayHigh, DayLow, Volume
MutualFunds: Id (FK to Securities), MorningStarRating
Positions: Id, SecurityId, BrokerageAccountId, Shares, Total
Orders: Id, SecurityId, BrokerageAccountId, Price, NumberOfShares
MarketIndexes: Id, Symbol, Last, Change, PercentChange
WatchLists: Id, Title
WatchListSecurity: WatchListId, SecurityId [junction table]
```

## Configuration

**App.config settings:**
```xml
<appSettings>
  <add key="LocalDataOnly" value="true|false" />
</appSettings>
```

When `LocalDataOnly=true`, external API calls are bypassed and database data is used directly.

## Dependencies

- **Entity Framework 6.1.3**: ORM for data persistence
- **Unity 2.1.505**: Dependency injection container
- **Microsoft.Practices.ServiceLocation**: Service locator pattern
- **jQuery 1.7.1**: Client-side scripting
- **jQuery UI 1.8.x**: Draggable tiles, interactions

## Usage Patterns

### Adding New Security Types
1. Extend `Security` abstract class
2. Add to `Securities` DbSet in `AccountAtAGlance`
3. Update `StockEngine.ParseSecurities()` with new type logic
4. Create corresponding database table mapping in `OnModelCreating`

### Extending Market Data
1. Add symbols to `_MarketIndexSymbols` array
2. Update `MarketIndex` entity with new fields
3. Modify `ParseMarketIndexes()` in `StockEngine`

### Account Operations
```csharp
// Get account with full navigation
var repo = ModelContainer.Instance.Resolve<IAccountRepository>();
var account = repo.GetAccount("Z485739880");

// Account includes: Orders, WatchList, Positions, Position.Security
```

## Notes

- Google Finance API (`http://www.google.com/ig/api`) is deprecated; external calls may fail
- `LocalDataOnly=true` recommended for development/offline scenarios
- Stored procedures `DeleteAccounts` and `DeleteSecuritiesAndExchanges` required in database
- Tile-based UI uses jQuery UI draggable for repositioning
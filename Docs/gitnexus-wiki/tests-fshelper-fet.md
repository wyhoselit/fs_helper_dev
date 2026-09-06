# Tests — FSHelper.FET

# Tests — FSHelper.FET Module Documentation

## Overview

The **FSHelper.FET** test module provides comprehensive unit tests for the Foreshow Helper FET (Flow Export Tool) library. This module validates core functionality for processing network traffic logs, log status data, and socket count/trap information.

## Purpose

Validate data processing pipelines for:
- Traffic log parsing and aggregation
- Log status node/group operations
- FetSocketCount and FetSocketTrap repository functions
- Configuration and engine components

## Key Components

### Test Classes

| Class | Namespace | Purpose |
|-------|-----------|---------|
| `LogStatusGroupTests` | `FET.LogStatus.Test` | Tests for LogStatusRepository group operations |
| `LogStatusRepositoryTests` | `FET.TrafficLog.Test` | Tests for raw log status node retrieval |
| `TrafficLogGroupTest` | `FET.TrafficLog.Test` | Tests for traffic group summaries |
| `TrafficNodeTest` | `FET.TrafficLog.Test` | Tests for individual traffic node operations |
| `TrafficRepositoryTest` | `FET.TrafficLog.Test` | Core traffic repository functionality |
| `FetSocketCountRepositoryTests` | `Foreshow.Helper.FET.Tests` | Socket count data operations |
| `FetSocketTrapRepositoryTests` | `Foreshow.Helper.FET.Tests` | Socket trap data operations |
| `LogFileConfigurationExtensionsTests` | `Foreshow.Helpers.FET.Tests` | Configuration file handling |
| `LogStatusEngineTests` | `Foreshow.Helpers.FET.Tests` | Log status engine operations |
| `RawAsyncEngineTests` | `Foreshow.Helpers.FET.Tests` | Async raw data parsing |
| `TrafficEngineTests` | `Foreshow.Helpers.FET.Tests` | Traffic engine operations |
| `TrafficExtensionsTests` | `Foreshow.Helpers.FET.Tests` | Traffic label parsing extensions |
| `TrafficFilterTests` | `Foreshow.Helper.FET.Model.Tests` | Filter equality and hashing |
| `LogFileConfigurationTests` | `Foreshow.Helper.FET.Test.Model` | Configuration persistence (ignored) |

### Extension Methods

Each test file includes print extension methods for console output:

- `PrintExtensionsLogStatus` - `PrintLogStatusNode()`
- `PrintExtensionsLogStatusGroup` - `PrintLogStatusGroup()`
- `PrintExtensionsTrafficNode` - `PrintTrafficNode()`
- `PrintExtensionsTrafficGroup` - `DebugPrintGroupIdList()`

## Architecture

```mermaid
graph TD
    A[Test Classes] --> B[Repository Pattern]
    B --> C[LogStatusRepository]
    B --> D[TrafficRepository]
    B --> E[FetSocketCountRepository]
    B --> F[FetSocketTrapRepository]
    C --> G[LogStatusEngine]
    D --> H[TrafficEngine]
    B --> I[RawAsyncEngine]
    J[LogFileConfiguration] --> B
    K[Filters] --> B
```

## Test Categories

Tests organized by category:

- `LogStatus.Repo.Raw` - Raw log status node operations
- `LogStatus.Repo.FirstTime` - First-time initialization scenarios
- `LogStatus.Repo.Update` - Log update operations
- `Traffic.Repo` - Traffic repository core functions
- `Traffic.Repo.TrafficNode` - Individual node operations
- `Traffic.Repo.TrafficNodeGroup` - Group-level operations
- `Traffic.Repo.TrafficNode.InComplete` - Incomplete node handling
- `Traffic.Repo.Simulation` - Log simulation features
- `Traffic.Repo.LogFolder` - Log folder management
- `Traffic.Repo.Empty` - Empty folder scenarios
- `Traffic.Repo.Update` - Update operations
- `Traffic.Repo.FirstTime` - First-time run tests
- `Traffic.History.All` - Historical data retrieval
- `Traffic.Status` - Status conversion operations
- `SocketCount.Repo.Test` - Socket count repository
- `SocketCount.Group.Test` - Socket count grouping
- `SocketTrap.Repo.Test` - Socket trap repository
- `SocketTrap.Group.Test` - Socket trap grouping
- `SocketTrap.Severity.Test` - Severity filtering
- `RawAsyncEngine` - Async parsing engine
- `Traffic.Engine` - Traffic engine
- `Traffic.Log.Index` - Log file indexing
- `Traffic.LogFileConfig` - Configuration (ignored)
- `Traffic.LogFileConfig` - Configuration tests (ignored)

## Data Flow

1. **Configuration Setup**: Tests create `LogFileConfiguration` with log folder paths
2. **Repository Initialization**: Repositories load log files into memory
3. **Data Retrieval**: Methods return typed collections (`TrafficNodes`, `LogStatusNodes`, etc.)
4. **Filtering**: `TrafficFilter`, `LogStatusFilter`, `FetSocketTrapFilter` apply criteria
5. **Grouping**: Group operations aggregate data by various dimensions
6. **Output**: Extension methods format results for console display

## Key Patterns

### Repository Pattern
```csharp
ITrafficRepository _trafficRepo = new TrafficRepository(CONFIG);
var nodes = _trafficRepo.GetTrafficNodes();
var groups = _trafficRepo.GetTrafficGroupIdList();
```

### Filter Pattern
```csharp
var filter = new TrafficFilter { GroupId = sampleGroupId };
var nodes = _trafficRepo.GetTrafficNodes(filter);
```

### Extension Method Pattern
```csharp
public static void PrintTrafficNode(this IEnumerable<TrafficNode> nodes, string title = "", int limit = 5)
```

## Dependencies

- `Microsoft.VisualStudio.TestTools.UnitTesting` - Test framework
- `Foreshow.Helper.FET` - Core library under test
- `Foreshow.Helper.FET.Model` - Domain models
- `Foreshow.Helper.FET.Helpers` - Helper classes
- `Foreshow.Helper.Model` - Shared models

## Sample Test Structure

```csharp
[TestClass]
public class TrafficRepositoryTests
{
    private readonly ITrafficRepository _trafficRepo = new TrafficRepository(GetConfig());
    
    private static LogFileConfiguration GetConfig()
    {
        return LogFileConfiguration.LogFolderSet(@"SampleLog\Traffic");
    }
    
    [TestMethod]
    [TestCategory("Traffic.Repo.TrafficNode")]
    public void GetTrafficNodesAllTest()
    {
        var trafficNodes = _trafficRepo.GetTrafficNodes();
        Assert.AreNotEqual(0, trafficNodes.Count);
        trafficNodes.PrintTrafficNode("Sample of All Nodes");
    }
}
```

## Test Data Locations

Tests reference sample data in:
- `SampleLog\Traffic` - Traffic log files
- `SampleLog\LogStatus` - Log status files
- `SampleLog\FetSocketCount` - Socket count logs
- `SampleLog\FetSocketTrap` - Socket trap logs

## Execution Notes

- Tests use `[TestCategory]` attributes for filtering
- Some tests marked `[Ignore]` for manual execution
- First-time run tests create temporary log folders
- Reset operations clean cache/history/backup folders between tests
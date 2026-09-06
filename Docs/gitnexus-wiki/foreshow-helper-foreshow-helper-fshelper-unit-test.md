# Foreshow.Helper — Foreshow.Helper-FSHelper.Unit.Test

# Foreshow.Helper-Unit.Test Documentation

## Overview

**Foreshow.Helper-Unit.Test** is a comprehensive test suite for the Foreshow.Helper library ecosystem. Contains unit tests, integration tests, and console test applications validating core functionality across communication, data handling, caching, and utility components.

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Foreshow.Helper-Unit.Test                 │
├─────────────────────────────────────────────────────────────┤
│  ┌──────────────────┐  ┌──────────────────┐  ┌─────────────┐ │
│  │ CommunicationTests│  │ CsvHelperTests   │  │ Foreshow.Helper.Test │
│  │                  │  │                  │  │             │ │
│  │ • Every8d Tests  │  │ • CSV Reading    │  │ • Cache     │ │
│  │ • Mail Tests     │  │   Tests          │  │ • DataTable │ │
│  │ • NetworkShare   │  │                  │  │ • DateRange │ │
│  │   Tests          │  │                  │  │ • Double    │ │
│  │ • XMPP Tests     │  │                  │  │   Range     │ │
│  └──────────────────┘  └──────────────────┘  │ • SQL       │ │
│  ┌─────────────────────────────────────────┐  │ • Extensions│ │
│  │ Foreshow.Helper.CSVHelper.Test          │  └─────────────┘ │
│  │ (Console App)                           │                    │
│  │ • Traffic Engine                        │                    │
│  │ • Network Data Processing                 │                    │
│  └─────────────────────────────────────────┘                    │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                   Foreshow.Helper Dependencies               │
├─────────────────────────────────────────────────────────────┤
│  • Foreshow.Helper (Core utilities)                         │
│  • Foreshow.Helper.Model (Data models)                        │
│  • Foreshow.Helper.Communication (Communication services)   │
│  • Foreshow.Helper.FET (Traffic Engine)                       │
│  • Foreshow.Helper.Repository (Data access)                 │
└─────────────────────────────────────────────────────────────┘
```

## Test Projects Structure

### 1. CommunicationTests
**Purpose**: Validate communication service implementations

**Components**:
- `Every8DAccesserTests.cs` - SMS gateway integration tests
- `MailSenderTests.cs` - Email sending functionality
- `NetworkShareAccesserTests.cs` - Network file system access
- `XmppAccesserTests.cs` - XMPP messaging protocol tests

**Key Test Patterns**:
```csharp
[TestClass]
public class Every8DAccesserTests
{
    private string _username = "0958189451";
    private string _password = "pwcn";
    
    [TestMethod]
    public void SendSmsTest()
    {
        using (var every8DHelper = Every8DAccesser.Access(_username, _password))
        {
            var credit = every8DHelper.GetCredit();
            Assert.IsTrue(credit > 0);
            var optStatus = every8DHelper.SendSms(subject, message, mobile);
            Assert.AreEqual(true, optStatus.Status);
        }
    }
}
```

### 2. CsvHelperTests
**Purpose**: Validate CSV parsing and data transformation

**Components**:
- `CsvHelperReadFuncTests.cs` - CSV reading with header/no-header scenarios
- Tests dynamic record parsing and format string replacement

### 3. Foreshow.Helper.Test
**Purpose**: Core utility functionality validation

**Components**:
- `InMemoryCacheTests.cs` - Cache operations (Get, Set, Update)
- `DataTableExtensionsTests.cs` - DataTable conversion and merging
- `DateRangeTests.cs` - Date range calculations
- `DoubleRangeTests.cs` - Numeric range validation
- `SqlHelperTests.cs` - Database query execution
- Extension method tests (String, IEnumerable, Object, Uri)

### 4. Foreshow.Helper.CSVHelper.Test (Console Application)
**Purpose**: Integration testing for traffic data processing

**Components**:
- `Program.cs` - Main test runner
- `Repo.cs` - Data models (NetworkNode, NetworkNodeData, NetworkDataFormat)
- `Helper/NetworkDataExtensions.cs` - Data transformation extensions
- Entity Framework database context for persistence testing

## Key Dependencies

### External Packages
- **CsvHelper** (v2.10.0/v2.13.2.0) - CSV parsing
- **EntityFramework** (v6.1.1) - Database operations
- **Newtonsoft.Json** (v6.0.6) - JSON serialization
- **Unity** (v3.5.1404.0) - Dependency injection

### Internal References
```xml
<ProjectReference Include="..\..\Foreshow.Helper\Foreshow.Helper.csproj" />
<ProjectReference Include="..\..\Foreshow.Helper.Model\Foreshow.Helper.Model.csproj" />
<ProjectReference Include="..\..\Foreshow.Helper.Communication\Foreshow.Helper.Communication.csproj" />
```

## Test Execution Flow

### Unit Test Pattern
1. Arrange test data and configuration
2. Act on target component
3. Assert expected outcomes
4. Clean up resources

### Integration Test Pattern
1. Establish external connections (SMS gateway, XMPP server, network shares)
2. Execute multi-step operations
3. Validate end-to-end results
4. Handle connection cleanup

## Running Tests

### MSTest Framework
```bash
# Run all tests
mstest /testcontainer:CommunicationTests\bin\Debug\CommunicationTests.dll

# Run specific test class
mstest /testcontainer:CommunicationTests.dll /testclass:MailSenderTests

# Run with detailed output
mstest /testcontainer:*.dll /detail:errormessage
```

### Console Application
```bash
# Build and run CSV helper test application
dotnet build Foreshow.Helper.CSVHelper.Test.csproj
.\bin\Debug\Foreshow.Helper.CSVHelper.Test.exe
```

## Test Categories

| Category | Test Classes | Purpose |
|----------|-------------|---------|
| Communication | Every8DAccesserTests, MailSenderTests, XmppAccesserTests | External service integration |
| Data Processing | CsvHelperReadFuncTests, DataTableExtensionsTests | Data transformation |
| Caching | InMemoryCacheTests | Cache behavior validation |
| Utilities | DateRangeTests, DoubleRangeTests, StringExtensionsTests | Helper function testing |
| Database | SqlHelperTests | Query execution |

## Configuration Files

### AssemblyInfo.cs (All Projects)
Contains version information and assembly metadata:
```csharp
[assembly: AssemblyVersion("1.2015.15216.0850")]
[assembly: AssemblyFileVersion("1.2015.15216.0850")]
```

### App.config (CSVHelper.Test)
Database connection strings and Entity Framework configuration:
```xml
<connectionStrings>
  <add name="RepoDBConnection" 
       connectionString="Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\Repo\Repository.mdf;Integrated Security=True" />
</connectionStrings>
```

## Code Quality Notes

### Test Data Management
- Hardcoded credentials in test files (requires secure handling in production)
- File paths reference local development environments
- Network resources require specific infrastructure access

### Test Isolation
- `using` statements ensure proper resource disposal
- `[TestCategory]` attributes for test grouping
- `[Ignore]` attribute for temporarily disabled tests

### Assertion Patterns
```csharp
// Status validation
Assert.AreEqual(true, optStatus.Status);

// Value comparison
Assert.IsTrue(credit > 0);

// Exception handling
try { /* test code */ }
catch (Exception exp) { Assert.Fail(exp.Message); }
```

## Extending Tests

### Adding New Test Class
1. Create `[TestClass]` decorated class
2. Add `[TestMethod]` decorated methods
3. Include necessary using statements
4. Reference required project dependencies

### Test Data Generation
```csharp
public List<TestClass> GenerateTestData(int count)
{
    return Enumerable.Range(1, count)
        .Select(i => new TestClass { Id = i, Name = $"Test{i}" })
        .ToList();
}
```

## Troubleshooting

### Common Issues
- **Missing NuGet packages**: Run `nuget restore` or enable Package Restore
- **Connection failures**: Verify external service credentials and network access
- **File path errors**: Update hardcoded paths to match local environment
- **Assembly version conflicts**: Check referenced project versions match

### Debug Output
Tests use `Console.WriteLine()` for diagnostic output. View in test runner output window or redirect to file for analysis.
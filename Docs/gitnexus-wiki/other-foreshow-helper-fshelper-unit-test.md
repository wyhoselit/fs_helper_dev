# Other — Foreshow.Helper-FSHelper.Unit.Test

# Other — Foreshow.Helper-FSHelper.Unit.Test

Test suite for Foreshow.Helper and related helper libraries. Covers CSV parsing, communication helpers (mail, SMS, network share), and XMPP messaging. Used for regression, integration, and smoke testing of utility code.

---

## Structure

- **Foreshow.Helper.CSVHelper.Test**  
  Console app. Manual and automated tests for CSV parsing, network data ETL, and DB integration.
- **CommunicationTests**  
  Unit tests for mail, SMS, and network share helpers.
- **CsvHelperTests**  
  Unit tests for CSV parsing helpers.
- **Hangouts.S22.Xmpp.Test / Hangouts.agsXMPP.Test / Hangouts.jabberNet.Test**  
  XMPP messaging integration tests.
- **Foreshow.Helper.Test**  
  Unit tests for core helpers (cache, string, time, JSON, etc).

---

## Foreshow.Helper.CSVHelper.Test

### Purpose

- Parse network device CSV logs.
- Transform to typed objects.
- Group, aggregate, and analyze network traffic data.
- Seed/test DB integration (Entity Framework).
- Manual smoke test for CSVHelper mapping and performance.

### Main Flow

`Program.Main`:
- Get all `.csv`/`.log` files in working dir (via `FileHelper.GetAllFiles`).
- For each file:
    - Print file name.
    - Call `TestHelper(file)` (default).
    - Other test methods (`ConvertData`, `ReadMapRecords`, etc) available but commented.

#### TestHelper

- Instantiate `TrafficEngine`.
- Call `GetTrafficNodes(file)` to parse and map CSV to network node objects.
- Group nodes by `GroupId`, print group info.

#### ConvertData

- Read CSV file with `CsvHelper`.
- Map to `NetworkDataFormat` via `NetworkDataMap`.
- Convert to `NetworkNode` and `NetworkNodeData` lists.
- Print elapsed time.

#### ReadMapRecords

- Read CSV, map to `NetworkDataFormat`.
- Print summary: total records, unique IDs, groups, top 20 by outbound throughput, down status list.
- Aggregates via LINQ.

#### CsvParseTest / ReadAllRecords

- Raw CSV parsing, print fields, measure performance.

---

### Data Model

Defined in `Repo.cs`:

- `NetworkDataFormat`: Raw CSV row, all fields as string except `Time`.
- `NetworkNode`: Device metadata (ID, group, resource info).
- `NetworkNodeData`: Device time-series data (PPS, errors, throughput).
- `NetworkDataContext`: Entity Framework `DbContext` for `NetworkNode` and `NetworkNodeData`.

Mapping helpers in `Helper/NetworkDataExtensions.cs`:
- `ToNetworkNode`, `ToNetworkNodeData`: Map `NetworkDataFormat` to typed objects.
- `ToNetworkNodes`, `ToNetworkNodeDatas`: Bulk mapping for lists.

---

### CSV Mapping

`NetworkDataMap` (inner class in `Program.cs`):
- Maps CSV columns to `NetworkDataFormat` properties by index.
- Used by `CsvHelper` for strong-typed parsing.

---

### Custom Type Conversion

`CustomTypeConverter` (inner class in `Program.cs`):
- Converts string to double, returns 0.0 on error or empty.
- Used for numeric fields in CSV.

---

### DB Integration

- `NetworkDataContext` uses connection string `RepoDBConnection` (see `App.config`).
- DB file: `Repo\Repository.mdf` (LocalDB).
- Migrations scaffolded but not used (`Migrations/Configuration.cs`).

---

## CommunicationTests

### Purpose

Unit/integration tests for communication helpers.

### Tests

- **Every8DAccesserTests**:  
  Test SMS sending and credit checking via Every8D API.
- **MailSenderTests**:  
  Test SMTP mail sending, with and without attachments.
- **NetworkShareAccesserTests**:  
  Test SMB network share access and file copy.

### Pattern

- Use real/test credentials (replace with safe values).
- Assert on expected outcomes (e.g., credit > 0, file exists).
- Print diagnostic info to console.

---

## CsvHelperTests

### Purpose

Unit tests for CSV parsing helpers using `CsvHelper` NuGet package.

---

## Hangouts.Xmpp Tests

### Purpose

Integration tests for XMPP messaging using different libraries:
- `S22.Xmpp`
- `agsXMPP`
- `jabberNet`

### Pattern

- Connect to XMPP server.
- Send message to test account.
- Print connection and roster info.

---

## Foreshow.Helper.Test

### Purpose

Unit tests for core helper methods:
- Caching
- String, time, and numeric extensions
- JSON serialization/deserialization
- DataTable and DB helpers

### Pattern

- Each helper has a corresponding test class.
- No test logic in `CommonHelperTests` (empty stub).

---

## Dependencies

- CsvHelper (CSV parsing)
- EntityFramework (DB integration)
- Newtonsoft.Json (JSON serialization)
- Unity (DI, not used in test logic)
- Microsoft.VisualStudio.QualityTools.UnitTestFramework (unit test runner)
- S22.Xmpp, agsXMPP, jabberNet (XMPP integration)

---

## Diagram

```mermaid
graph TD
    subgraph CSVHelper.Test
        Main -->|calls| TestHelper
        Main -->|calls| ConvertData
        Main -->|calls| ReadMapRecords
        TestHelper -->|calls| TrafficEngine
        ConvertData -->|calls| CsvHelper
        ReadMapRecords -->|calls| CsvHelper
        CsvHelper -->|maps| NetworkDataMap
        NetworkDataFormat -->|maps to| NetworkNode
        NetworkDataFormat -->|maps to| NetworkNodeData
        NetworkNode -->|EF| NetworkDataContext
        NetworkNodeData -->|EF| NetworkDataContext
    end
```

---

## Integration

- Tests depend on Foreshow.Helper, Foreshow.Helper.Model, Foreshow.Helper.FET, and Foreshow.Helper.Repository projects.
- CSV tests expect CSV/log files in working directory.
- DB tests expect LocalDB and `Repo\Repository.mdf` present.
- Communication tests require network access and valid credentials.

---

## Extending

- Add new test files to appropriate test project.
- For new CSV formats, extend `NetworkDataFormat` and `NetworkDataMap`.
- For new communication helpers, add test class in `CommunicationTests`.
- For new XMPP libraries, add new test project or class.

---

## Notes

- No test runner abstraction; tests use MSTest attributes.
- No mocking; tests hit real services and files.
- No test data generation; expects real or staged data.
- Console output used for diagnostics, not structured logs.
- Some test classes are stubs or incomplete.

---

## Summary

Test suite covers CSV parsing, network data ETL, DB integration, communication helpers, and XMPP messaging. Used for regression and integration testing of Foreshow.Helper utilities. Extend by adding new test classes or methods as needed.
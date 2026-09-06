# Release.Packages — FsWebApp.Fpg

# Release.Packages — FsWebApp.Fpg

## Purpose

FPG module for FsWebApp exposing performance and WinRT data APIs under `/sdata/fpg/`. Provides CSV and JSON endpoints for `scomperf` and `winrt` datasets.

## Configuration

**File:** `FsWeb.WebApp.Modules.Fpg.dll.config`

Assembly binding redirects ensure correct dependency versions at runtime:

| Assembly | Public Key Token | Redirect Range | Target Version |
|----------|------------------|----------------|----------------|
| Newtonsoft.Json | 30ad4fe6b2a6aeed | 0.0.0.0–9.0.0.0 | 9.0.0.0 |
| System.Data.SQLite | db937bc2d44ff139 | 0.0.0.0–1.0.105.1 | 1.0.105.1 |
| System.Data.SQLite.EF6 | db937bc2d44ff139 | 0.0.0.0–1.0.105.1 | 1.0.105.1 |
| SQLite.CodeFirst | eb96ba0a78d831a7 | 0.0.0.0–1.3.0.17 | 1.3.0.17 |

SQLite dependencies suggest local data storage. EF6 + CodeFirst indicates ORM usage.

## API Endpoints

**View:** `Views/Fpg/index.cshtml` — documents available endpoints

| Endpoint | Formats | Description |
|----------|---------|-------------|
| `/sdata/fpg/scomperf` | `.csv`, `.json` | SCOM performance data |
| `/sdata/fpg/winrt` | `.csv`, `.json` | WinRT (Windows Runtime) data |

Both endpoints support content negotiation via extension.

## Architecture

```mermaid
graph LR
    A[Client] --> B[/sdata/fpg/scomperf.csv]
    A --> C[/sdata/fpg/scomperf.json]
    A --> D[/sdata/fpg/winrt.csv]
    A --> E[/sdata/fpg/winrt.json]
    B --> F[FPG Module]
    C --> F
    D --> F
    E --> F
    F --> G[(SQLite DB)]
    F --> H[Newtonsoft.Json]
    F --> I[Entity Framework 6]
```

## Integration Points

- **Host application:** FsWebApp (ASP.NET MVC/Web API)
- **Data layer:** SQLite via EF6 CodeFirst
- **Serialization:** Newtonsoft.Json 9.0
- **Routing:** Attribute or convention-based under `/sdata/fpg/`

## Deployment Notes

- Config file must deploy alongside `FsWeb.WebApp.Modules.Fpg.dll`
- Binding redirects prevent version conflicts with host app dependencies
- SQLite native binaries (x86/x64) must be present in runtime directory

## Missing Implementation Details

Controller/action code not provided. Expected implementation:
- `FpgController` with `Scomperf()` and `Winrt()` actions
- Format detection via route constraint or `Accept` header
- EF6 `DbContext` for SQLite queries
- CSV serialization (likely `CsvHelper` or custom)

Add when: controller source becomes available.
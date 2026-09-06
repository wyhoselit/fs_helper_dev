# Other — changelog.txt

# changelog.txt

Historical change log for FsWebApp project. Documents releases, bug fixes, and feature additions from Oct–Nov 2016.

## Format

Each entry:
```
<ISO8601 timestamp> :: (Issue #<num>) : <component> [<tag>] <description>
```

Tags:
- `[!]` — bug fix
- `[+]` — new feature
- `[-]` — removal (rare)

Components reference: `FsWebApp`, `FsWeb.WebApp`, `FsWeb.Repository`, `FsWeb.Modules`, `FsWeb.Modules.TWM`, `FsWeb.Status.Provider`, `NetIQ.Repo`.

## Key Themes

| Period | Focus |
|--------|-------|
| Oct 11–25 | Module restructuring, TWM (Taiwan Mobile) connector, plugin auto-registration |
| Oct 26–Nov 2 | SQLite datetime UTC fixes, in-memory DbContext issues, status provider hangs |
| Nov 3–9 | Repository query optimization, connector state, OperationStatus.Message time format |

## Notable Changes

- **2016-10-11**: Modules separated into own projects; plugin auto-import added; TWM module created
- **2016-10-19**: Module menu from scripts; ng-module for multiple ng-app; cache info + CleanCache
- **2016-10-24**: SQLite datetime default UTC fixed
- **2016-11-02**: `No ambient DbContext of type SqLiteCacheDbContext found` fixed
- **2016-11-04**: Connectors moved to simplify SQLite updates
- **2016-11-09**: `OperationStatus.Message` time format fixed; current time added

## Usage

Reference for:
- Tracing when a bug was introduced/fixed
- Understanding module evolution (especially TWM connector)
- Audit trail for issue numbers in commit messages

## Location

Root of repository. Not parsed by build tools — human-readable only.
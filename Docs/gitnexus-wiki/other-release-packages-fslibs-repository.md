# Other — Release.Packages-FsLibs.Repository

# FsLibs.Repository Configuration

Config files for `Foreshow.Helper.Repository` library. Handle logging and DB provider registration.

## Logging (`FSHelper.Log.config`)
Use log4net. Root level set to `DEBUG`.

### Appenders
| Name | Target | Level Range | File Pattern |
| :--- | :--- | :--- | :--- |
| `Console` | Console | INFO $\rightarrow$ FATAL | N/A |
| `RollingError` | File | ERROR $\rightarrow$ FATAL | `Logs\FSHelper_Error_MMdd.log` |
| `RollingInfo` | File | INFO $\rightarrow$ FATAL | `Logs\FSHelper_Info_dd.log` |
| `RollingDebug` | File | DEBUG $\rightarrow$ FATAL | `Logs\FSHelper_Debug_dd.log` |

**File Settings:**
- Max size: 2MB.
- Backups: 2.
- Locking: `MinimalLock`.

## Database (`Foreshow.Helper.Repository.dll.config`)
EF6 configuration for multi-DB support.

### Providers
- **MySQL**: `MySql.Data.MySqlClient` (v6.9.9.0).
- **SQLite**: `System.Data.SQLite.EF6`.

### DbProviderFactories
Registers factories for:
- `MySql.Data.MySqlClient`
- `System.Data.SQLite.EF6`
- `System.Data.SQLite`

### Runtime
Binding redirect forces `MySql.Data` versions `0.0.0.0-6.9.9.0` to `6.9.9.0`.
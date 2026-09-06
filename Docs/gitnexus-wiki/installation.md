# Installation

# Installation Module: `fsWebAppInstall.cmd`

## Purpose
Automate deployment of `FsWebAppServiceElk` service. Handles process termination, directory cleanup, file synchronization, and service lifecycle management.

## Workflow
1. **Targeting**: Accepts install path via argument or interactive prompt.
2. **Cleanup**:
   - Stops `FSWebHostElk` service.
   - Force-kills `fsWeb.WebApp.Elk.exe` until process terminates.
   - Removes existing `Plugins`, `Views`, and `*module*.dll` files.
3. **Deployment**: `xcopy` source `FsWebApp` directory to target.
4. **Initialization**: Executes binary if fresh install.
5. **Service Recovery**: Starts `FSWebHostElk` and polls `sc query` until `RUNNING` state.

## Components
- `fsWebAppInstall.cmd`: Main logic. Requires Administrator privileges.
- `getadmin-install.vbs`: Wrapper to elevate `fsWebAppInstall.cmd` via UAC.

## Execution Flow
```mermaid
graph TD
    A[Start] --> B{Elevate via VBS}
    B --> C[Stop Service]
    C --> D[Kill Process]
    D --> E[Cleanup Files]
    E --> F[Xcopy Files]
    F --> G[Start Service]
    G --> H[Poll Status]
    H --> I[Done]
```

## Usage
Run `getadmin-install.vbs` to trigger installation with required permissions.

## Security Warning
- Script executes with elevated privileges.
- `taskkill /F` performs hard termination; ensure data persistence before execution.
- `xcopy` overwrites existing files without backup.
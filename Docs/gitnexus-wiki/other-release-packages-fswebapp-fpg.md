# Other — Release.Packages-FsWebApp.Fpg

# FsWebApp.Fpg Module

## Purpose

FsWebApp.Fpg module provide API endpoints for performance data. It serves CSV and JSON data for two specific performance metrics: scomperf and winrt.

## Key Components

### Configuration

The module uses a configuration file to manage assembly bindings for Newtonsoft.Json, System.Data.SQLite, System.Data.SQLite.EF6, and SQLite.CodeFirst. This ensures compatibility with specific versions of these libraries.

### Views

The module includes a single view file, `index.cshtml`, which displays a list of available API endpoints. Each endpoint is linked to both CSV and JSON versions of the data.

## How It Works

The FsWebApp.Fpg module works by providing API endpoints that serve performance data in CSV and JSON formats. The data is accessed through the `/sdata/fpg` path, with specific endpoints for `scomperf` and `winrt` metrics.

### Mermaid Diagram

```mermaid
graph LR
    A[FsWebApp.Fpg Module] --> B[Configuration]
    A --> C[Views]
    C --> D[index.cshtml]
```

## Connecting to the Rest of the Codebase

The FsWebApp.Fpg module is a standalone component that does not have internal or outgoing calls. It is designed to be self-contained and does not interact with other modules or components in the codebase.
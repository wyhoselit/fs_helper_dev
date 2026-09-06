# Release.Packages — FsWebApp.TstarTel

# Release.Packages — FsWebApp.TstarTel

## Purpose
- UI page listing sdata/tstartel API endpoints.
- Provides CSV, JSON, mapping links for cpu, mem, disk, posfos, estore.
- Part of Foreshow WebApp, accessed via `/sdata/tstartel`.

## How it works
- Nancy route renders `Views/sdata/TstarTel/index.cshtml`.
- View inherits `Nancy.ViewEngines.Razor.NancyRazorViewBase<dynamic>`.
- Sets `ViewBag.Title`.
- Defines Angular module `app_tstartel`.
- Renders breadcrumb, header, and a box with unordered list of links.
- No server‑side logic; data fetched via linked APIs.

## Key components
- **View file**: `Views/sdata/TstarTel/index.cshtml`
- **Angular module**: `app_tstartel`
- **UI sections**:
  - `.content-header` with breadcrumb.
  - `.box.box-default` listing endpoints.
- **Endpoint links**:
  - `/sdata/tstartel/cpu` (csv, json, mapping)
  - `/sdata/tstartel/mem` (csv, json, mapping)
  - `/sdata/tstartel/disk` (csv, json, mapping)
  - `/sdata/tstartel/posfos` (csv, json, mapping)
  - `/sdata/tstartel/estore` (csv, json, mapping)

## Connection to codebase
- Part of `Release.Packages` project.
- Located under `FsWebApp.TstarTel/Views/sdata/TstarTel/`.
- Likely mapped in Nancy route config to `/sdata/tstartel`.
- Depends on shared layout and Bootstrap (fa icons, box styles).
- No internal calls; relies on backend services implementing listed endpoints.

## Architecture diagram
```mermaid
graph TD
    A[Browser] --> B[/sdata/tstartel Nancy Route]
    B --> C[Views/sdata/TstarTel/index.cshtml]
    C --> D[Angular module app_tstartel]
    D --> E[UI components]
    E --> F[API endpoints (cpu, mem, disk, posfos, estore)]
    F --> G[Backend services]
```

## Notes
- No execution flows detected.
- View is static; dynamic content comes from linked APIs.
- Use of `NancyRazorViewBase<dynamic>` allows future dynamic binding.
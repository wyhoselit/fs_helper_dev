# Web Application

# Web Application Module

## Purpose
Provides UI layer for Foreshow Repository. Uses NancyFX Razor views and AdminLTE 2 theme for dashboard and form management.

## Architecture
Module acts as presentation layer. Views consume data via client-side controllers.

```mermaid
graph TD
    V[Razor Views] --> C[JS Controllers]
    C --> API[Backend API]
    C --> Libs[jQuery/Plugins]
```

## Key Components

### 1. Views (`/Views/Admin/`, `/Views/AdminLTE2/`)
*   **Admin**: Connector configuration and management.
*   **AdminLTE2**: Reusable UI components (Charts, Forms, Editors).
*   **Engine**: `NancyRazorViewBase<dynamic>`.

### 2. Client Controllers (`/Scripts/fsdashboard/`)
*   **fsdbPerformanceController.js**: Handles performance metrics rendering.
*   **fsdbHealthStateController.js**: Manages health status visualization.
*   **Logic**:
    *   `idealTextColor`: Calculates contrast for UI elements.
    *   `rendered*`: DOM update functions.

### 3. Dependencies
*   **AdminLTE 2**: Layout and CSS framework.
*   **Flot/ChartJS**: Data visualization.
*   **jQuery**: DOM manipulation and AJAX.

## Data Flow
1.  **Request**: User navigates to route.
2.  **Render**: Nancy renders Razor view.
3.  **Fetch**: JS controllers call `ApiData` to retrieve JSON.
4.  **Update**: Controllers invoke `rendered*` functions to update DOM.

## Integration
*   **API**: Controllers communicate with backend via `ApiData`.
*   **Formatting**: `formatXml` used for raw data processing in health views.
*   **Styling**: Global styles managed via AdminLTE 2 assets.
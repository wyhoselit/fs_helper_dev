# Other — Foreshow.Helper-Foreshow.Helper.Repository

# Foreshow.Helper.Repository Module

## Purpose

Module generate POCO classes from database tables. Simplify data access by providing strongly-typed classes that map to database tables. Reduce boilerplate code by automating the creation of these classes. Improve developer productivity by providing a clear, type-safe interface to the database.

## Key Components

### DbTablesPocoClass.tt

T4 template generate POCO classes from database tables. Connect to SQL Server database, retrieve table schema, generate C# classes with properties matching table columns. Use `GetNetDataType` method map SQL data types to .NET data types.

```csharp
<#@ template language="C#" debug="True" #>

<#@ assembly name="System" #>
<#@ assembly name="System.Data" #>
<#@ assembly name="System.Core" #>
<#@ assembly name="System.Xml" #>

<#@ assembly name="Microsoft.SqlServer.ConnectionInfo" #>
<#@ assembly name="Microsoft.SqlServer.Management.Sdk.Sfc" #>
<#@ assembly name="Microsoft.SqlServer.Smo" #>

<#@ import namespace="System" #>
<#@ import namespace="System.Text" #>
<#@ import namespace="System.Xml" #>
<#@ import namespace="Microsoft.SqlServer.Management.Smo" #>
<#@ import namespace="System.Data.SqlClient" #>
<#@ import namespace="Microsoft.SqlServer.Management.Common" #>

namespace Namespace
{
   var datasource = ".\SQLExpress"
   var databaseName = "testDb";
   var serverConnection = new SqlConnection(
           @"Data Source="+ datasource +"; Integrated Security=true; Initial Catalog=" + databaseName);
   var svrConnection = new ServerConnection(serverConnection);

   Server srv = new Server(svrConnection);
   foreach (Table table in srv.Databases[databaseName].Tables)
   {
#>
        class <#= table.Name #>
        {
            <#
                foreach (Column col in table.Columns)
                {
                #>
                    public <#= GetNetDataType(col.DataType.Name) #> <#= col.Name #> { get; set; }
                <#
                }
             #>
        }

<#            }
#>
}
```

### DbContextScopeOption.cs

Enum define behavior of `DbContextScope`. Control whether new scope join existing ambient scope or force creation of new scope. Use `JoinExisting` for most cases to ensure atomic commits/rollbacks. Use `ForceCreateNew` for cases where changes must be persisted regardless of transaction outcome.

```csharp
namespace Foreshow.Helper.Repository.Entity
{
    public enum DbContextScopeOption
    {
        JoinExisting,
        ForceCreateNew
    }
}
```

### RepositoryActionState.cs

Enum represent status of repository actions. Use to indicate success/failure of CRUD operations. Values: `Ok`, `Created`, `Updated`, `NotFound`, `Deleted`, `NothingModified`, `Error`.

```csharp
namespace Foreshow.Helper.Repository.Model
{
    public enum RepositoryActionStatus
    {
        Ok,
        Created,
        Updated,
        NotFound,
        Deleted,
        NothingModified,
        Error
    }
}
```

## How It Works

1. **Generate POCO classes**: Use `DbTablesPocoClass.tt` template to generate C# classes from database tables. Template connect to SQL Server, retrieve table schema, generate classes with properties matching table columns.
2. **Use POCO classes**: Use generated classes in application code to interact with database. Classes provide strongly-typed interface to database tables.
3. **Manage DbContext scope**: Use `DbContextScope` and `DbContextScopeOption` to control behavior of `DbContext`. Join existing scope for atomic commits/rollbacks. Force new scope for cases where changes must be persisted regardless of transaction outcome.
4. **Handle repository actions**: Use `RepositoryActionState` enum to track status of repository actions. Indicate success/failure of CRUD operations.

## Dependencies

- EntityFramework
- log4net
- MySql.Data
- MySql.Data.Entity.EF6
- Newtonsoft.Json
- System.Data.SQLite
- System.Data.SQLite.EF6
- System.Data.SQLite.Linq

## Configuration

Configure database providers in `app.config`. Define providers for MySQL and SQLite. Specify invariant names and types for each provider.

```xml
<entityFramework>
    <providers>
        <provider invariantName="MySql.Data.MySqlClient" type="MySql.Data.MySqlClient.MySqlProviderServices, MySql.Data.Entity.EF6, Version=6.9.9.0, Culture=neutral, PublicKeyToken=c5687fc88969c44d"></provider>
        <provider invariantName="System.Data.SQLite.EF6" type="System.Data.SQLite.EF6.SQLiteProviderServices, System.Data.SQLite.EF6" />
    </providers>
</entityFramework>
```

## Usage

1. Generate POCO classes using `DbTablesPocoClass.tt` template.
2. Use generated classes in application code to interact with database.
3. Manage `DbContext` scope using `DbContextScope` and `DbContextScopeOption`.
4. Track status of repository actions using `RepositoryActionState` enum.

## Mermaid Diagram

```mermaid
classDiagram
    class DbTablesPocoClass.tt {
        +GeneratePocoClasses()
    }
    class DbContextScopeOption {
        <<enum>>
        JoinExisting
        ForceCreateNew
    }
    class RepositoryActionState {
        <<enum>>
        Ok
        Created
        Updated
        NotFound
        Deleted
        NothingModified
        Error
    }
    DbTablesPocoClass_tt["DbTablesPocoClass.tt"] --> DbContextScopeOption : uses
    DbTablesPocoClass_tt["DbTablesPocoClass.tt"] --> RepositoryActionState : uses
```
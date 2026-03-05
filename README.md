# JG.TenantKit

[![NuGet](https://img.shields.io/nuget/v/JG.TenantKit?logo=nuget)](https://www.nuget.org/packages/JG.TenantKit)
[![Downloads](https://img.shields.io/nuget/dt/JG.TenantKit?color=%230099ff&logo=nuget)](https://www.nuget.org/packages/JG.TenantKit)
[![License](https://img.shields.io/badge/license-Apache--2.0-blue.svg)](./LICENSE)
[![CI](https://github.com/jamesgober/dotnet-tenant-kit/actions/workflows/ci.yml/badge.svg)](https://github.com/jamesgober/dotnet-tenant-kit/actions)

---

A multi-tenancy library for .NET 8 ASP.NET Core applications. Resolves the current tenant from incoming requests, isolates data and configuration per tenant, and integrates cleanly with dependency injection.

## Features

- **Flexible Tenant Resolution** — Resolve tenants from subdomains (`tenant.example.com`), HTTP headers (`X-Tenant-ID`), URL paths (`/acme/api`), query strings (`?tenant=acme`), or JWT claims
- **Resolution Pipeline** — Chain multiple resolvers; the first to match wins
- **Tenant Context** — Access the current tenant anywhere via `ITenantContext`
- **Tenant Store** — Configure and look up tenant metadata (display name, enabled status, connection strings, custom properties)
- **Request-Scoped** — Tenant is resolved once per request and cached in `HttpContext.Items`
- **Built-in Stores** — In-memory store for development, configuration-based store for appsettings.json
- **Zero External Dependencies** — Uses only `Microsoft.Extensions.*` and `Microsoft.AspNetCore.*`
- **Production-Ready** — Fully tested, performant, and thread-safe

## Installation

```bash
dotnet add package JG.TenantKit
```

## Quick Start

### 1. Register Services

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddTenantKit(options =>
    {
        options.FallbackTenantId = "default"; // Optional fallback
    })
    .AddHeaderTenantResolver()          // Resolve from X-Tenant-ID header
    .AddInMemoryTenantStore(new Dictionary<string, TenantInfo>
    {
        ["acme"] = new("acme", "ACME Corp", isEnabled: true),
        ["globex"] = new("globex", "Globex Corporation", isEnabled: true)
    });

var app = builder.Build();

// Add middleware early in the pipeline
app.UseTenantResolution();

app.Run();
```

### 2. Use the Tenant Context

```csharp
[ApiController]
[Route("api/[controller]")]
public class DataController : ControllerBase
{
    private readonly ITenantContext _tenantContext;

    public DataController(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    [HttpGet]
    public IActionResult GetData()
    {
        if (!_tenantContext.IsResolved)
        {
            return BadRequest("No tenant resolved");
        }

        return Ok(new { tenantId = _tenantContext.TenantId });
    }
}
```

## Resolution Strategies

Register one or more resolvers. They are tried in order; the first to return a non-null result wins.

### Header Resolver
Reads tenant ID from an HTTP header (default: `X-Tenant-ID`).

```csharp
builder.Services
    .AddTenantKit()
    .AddHeaderTenantResolver()
    .AddHeaderTenantResolver("X-Org-ID"); // Custom header name
```

### Subdomain Resolver
Extracts tenant ID from the first subdomain segment (e.g., `tenant.example.com` → `"tenant"`). Ignores `www` and `api`.

```csharp
builder.Services
    .AddTenantKit()
    .AddSubdomainTenantResolver();
```

### Route Resolver
Extracts tenant ID from the first path segment (e.g., `/acme/api/data` → `"acme"`).

```csharp
builder.Services
    .AddTenantKit()
    .AddRouteTenantResolver();
```

### Query String Resolver
Reads tenant ID from a query string parameter (default: `tenant`).

```csharp
builder.Services
    .AddTenantKit()
    .AddQueryStringTenantResolver()
    .AddQueryStringTenantResolver("org"); // Custom parameter name
```

### Claim Resolver
Extracts tenant ID from an authenticated user's claims (default claim type: `tenant_id`).

```csharp
builder.Services
    .AddTenantKit()
    .AddClaimTenantResolver()
    .AddClaimTenantResolver("org_id"); // Custom claim type
```

## Tenant Stores

### In-Memory Store (Development)

```csharp
var tenants = new Dictionary<string, TenantInfo>
{
    ["acme"] = new("acme", "ACME Corp", isEnabled: true, "Server=localhost;Database=acme"),
    ["globex"] = new("globex", "Globex Corp", isEnabled: true, "Server=localhost;Database=globex")
};

builder.Services.AddInMemoryTenantStore(tenants);
```

### Configuration Store (appsettings.json)

```csharp
builder.Services.AddConfigurationTenantStore();
```

In `appsettings.json`:

```json
{
  "Tenants": {
    "acme": {
      "DisplayName": "ACME Corporation",
      "IsEnabled": true,
      "ConnectionString": "Server=localhost;Database=acme",
      "Properties": {
        "Feature1": "enabled",
        "Feature2": "disabled"
      }
    },
    "globex": {
      "DisplayName": "Globex Corporation",
      "IsEnabled": true,
      "ConnectionString": "Server=localhost;Database=globex"
    }
  }
}
```

### Custom Store

Implement `ITenantStore` for database, API, or other backends:

```csharp
public class DatabaseTenantStore : ITenantStore
{
    private readonly IDbConnection _connection;

    public DatabaseTenantStore(IDbConnection connection)
    {
        _connection = connection;
    }

    public async ValueTask<TenantInfo?> GetByIdAsync(string tenantId, CancellationToken cancellationToken = default)
    {
        // Query database, return TenantInfo or null
        var row = await _connection.QueryFirstOrDefaultAsync(
            "SELECT * FROM Tenants WHERE Id = @id",
            new { id = tenantId });

        if (row == null) return null;

        return new TenantInfo(
            row.Id,
            row.DisplayName,
            row.IsEnabled,
            row.ConnectionString,
            row.Properties);
    }
}

builder.Services
    .AddTenantKit()
    .AddHeaderTenantResolver()
    .AddTenantStore<DatabaseTenantStore>();
```

## Configuration

### TenantKitOptions

```csharp
builder.Services.AddTenantKit(options =>
{
    // Tenant ID to use if resolution fails and no tenant is required
    options.FallbackTenantId = "default";

    // How long to cache tenant lookups (default: 5 minutes)
    options.CacheTtl = TimeSpan.FromMinutes(10);

    // Require a resolved tenant, or allow anonymous access (default: true)
    options.RequireResolution = true;

    // Custom header name for header resolver (default: X-Tenant-ID)
    options.TenantHeaderName = "X-Custom-Tenant";

    // Custom claim type for claim resolver (default: tenant_id)
    options.TenantClaimType = "org_id";
});
```

## Tenant Info Properties

Store custom metadata per tenant:

```csharp
var tenantInfo = new TenantInfo(
    tenantId: "acme",
    displayName: "ACME Corporation",
    isEnabled: true,
    connectionString: "Server=localhost;Database=acme",
    properties: new Dictionary<string, object>
    {
        ["FeatureXEnabled"] = true,
        ["MaxUsers"] = 100,
        ["Theme"] = "dark"
    }
);

// Access properties in your application
var features = tenantContext.Properties["FeatureXEnabled"];
```

## Middleware Behavior

The `UseTenantResolution()` middleware:

1. Runs early in the pipeline (before auth, routing, etc.)
2. Attempts to resolve the tenant using registered resolvers
3. Falls back to `FallbackTenantId` if configured
4. Returns 400 Bad Request if no tenant is resolved and `RequireResolution = true`
5. Returns 403 Forbidden if the resolved tenant is disabled
6. Populates `ITenantContext` and stores the tenant ID in `HttpContext.Items`

## Caching

Tenant lookups are cached per-request in `HttpContext.Items` to avoid repeated resolution. If you register an `ITenantStore`, tenant metadata is cached with a TTL (configurable via `TenantKitOptions.CacheTtl`).

## Performance

- **Zero allocations on cache hits** for resolution (ValueTask)
- **No LINQ** in hot paths
- **Ordinal string comparison** for tenant ID matching
- **Request-scoped context** — no global state or locks
- **Concurrent-safe** — thread-safe for multi-instance deployments

## Thread Safety

All public types are thread-safe for concurrent requests. The `ITenantContext` is scoped per request, so isolation is automatic.

## License

Licensed under the Apache License 2.0. See [LICENSE](LICENSE) for details.

## Contributing

Contributions are welcome! Please open an issue or pull request on [GitHub](https://github.com/jamesgober/dotnet-tenant-kit).

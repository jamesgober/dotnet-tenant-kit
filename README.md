# dotnet-tenant-kit

[![NuGet](https://img.shields.io/nuget/v/JG.TenantKit?logo=nuget)](https://www.nuget.org/packages/JG.TenantKit)
[![Downloads](https://img.shields.io/nuget/dt/JG.TenantKit?color=%230099ff&logo=nuget)](https://www.nuget.org/packages/JG.TenantKit)
[![License](https://img.shields.io/badge/license-Apache--2.0-blue.svg)](./LICENSE)
[![CI](https://github.com/jamesgober/dotnet-tenant-kit/actions/workflows/ci.yml/badge.svg)](https://github.com/jamesgober/dotnet-tenant-kit/actions)

---

Multi-tenancy for .NET ASP.NET Core applications. Resolve tenants from subdomains, headers, paths, or claims. Isolate configuration and data per tenant. Designed for SaaS applications serving multiple customers from a single deployment.

## Features

- **Multiple resolution strategies** — subdomain, header, path segment, JWT claim, query string
- **Composite resolution** — chain strategies with fallback (try subdomain, then header, then default)
- **Per-tenant configuration** — override app settings per tenant via `IOptionsSnapshot<T>`
- **Tenant context** — `ITenantContext` injectable anywhere in the request pipeline
- **Pluggable tenant store** — in-memory, database, or custom `ITenantStore` implementation
- **Result caching** — resolved tenants cached per-request with optional cross-request TTL
- **Connection string resolution** — per-tenant database routing for data isolation
- **Early pipeline execution** — middleware resolves tenant before auth and routing

## Installation

```bash
dotnet add package JG.TenantKit
```

## Quick Start

```csharp
builder.Services.AddTenantKit(options =>
{
    options.Strategy = TenantResolutionStrategy.Subdomain;
    options.FallbackTenantId = "default";
    options.CacheDuration = TimeSpan.FromMinutes(5);
});

builder.Services.AddTenantStore<DatabaseTenantStore>();

// Access in any service
public class OrderService(ITenantContext tenant)
{
    public string GetConnectionString() => tenant.Current.ConnectionString;
}
```

## Documentation

- **[API Reference](./docs/API.md)** — Full API documentation and examples

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

Licensed under the Apache License 2.0. See [LICENSE](./LICENSE) for details.

---

**Ready to get started?** Install via NuGet and check out the [API reference](./docs/API.md).

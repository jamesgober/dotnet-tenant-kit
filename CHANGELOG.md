# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

- _No changes yet._

## [1.0.0] - 2026-03-04

### Added

- `ITenantContext` interface for accessing resolved tenant information
- `ITenantResolver` interface for implementing custom tenant resolution strategies
- `ITenantStore` interface for retrieving tenant metadata
- `TenantInfo` record containing tenant configuration (ID, display name, enabled status, connection string, custom properties)
- `SubdomainResolver` for resolving tenants from request subdomain
- `HeaderResolver` for resolving tenants from HTTP headers
- `RouteResolver` for resolving tenants from URL path segments
- `QueryStringResolver` for resolving tenants from query string parameters
- `ClaimResolver` for resolving tenants from authenticated user claims
- `CompositeTenantResolver` for chaining multiple resolvers with priority
- `InMemoryTenantStore` for in-memory tenant configuration (development/testing)
- `ConfigurationTenantStore` for reading tenant configuration from appsettings.json
- `CachedTenantStore` for caching tenant lookups with configurable TTL
- `TenantResolutionMiddleware` for resolving tenants early in the request pipeline
- `TenantKitOptions` for configuring resolution behavior, fallback tenant, cache duration, header/claim names
- DI extension methods: `AddTenantKit()`, `AddTenantResolver<T>()`, `AddTenantStore<T>()`
- Built-in DI extensions: `AddHeaderTenantResolver()`, `AddSubdomainTenantResolver()`, `AddRouteTenantResolver()`, `AddQueryStringTenantResolver()`, `AddClaimTenantResolver()`, `AddInMemoryTenantStore()`, `AddConfigurationTenantStore()`
- `UseTenantResolution()` middleware extension for ASP.NET Core
- Full XML documentation on all public APIs
- Comprehensive test coverage (26+ tests) covering all resolvers, stores, middleware, and integration scenarios
- Source-generated logging via LoggerMessage attributes

[1.0.0]: https://github.com/jamesgober/dotnet-tenant-kit/releases/tag/1.0.0

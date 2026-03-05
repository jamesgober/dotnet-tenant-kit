namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods for registering TenantKit services.
/// </summary>
public static class TenantKitServiceCollectionExtensions
{
	/// <summary>
	/// Adds TenantKit services to the dependency injection container.
	/// </summary>
	/// <param name="services">The service collection to add services to.</param>
	/// <param name="configure">An optional action to configure tenant kit options.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddTenantKit(
		this IServiceCollection services,
		Action<TenantKitOptions>? configure = null)
	{
		ArgumentNullException.ThrowIfNull(services);

		var options = new TenantKitOptions();
		configure?.Invoke(options);
		options.Validate();

		services.AddSingleton(options);
		services.AddScoped<ITenantContext, TenantContext>();
		services.AddScoped<ITenantDatabaseResolver, TenantDatabaseResolver>();

		// Register default resolver (empty composite that will be replaced)
		services.AddScoped<ITenantResolver>(sp =>
		{
			var registered = sp.GetService(typeof(IEnumerable<ITenantResolver>)) as IEnumerable<ITenantResolver>;
			var resolvers = registered?.Where(r => r != null).ToArray() ?? [];

			if (resolvers.Length == 0)
			{
				throw new InvalidOperationException(
					"No tenant resolvers have been registered. " +
					"Use services.AddTenantResolver<T>() to register at least one resolver.");
			}

			return new CompositeTenantResolver(resolvers);
		});

		return services;
	}

	/// <summary>
	/// Adds a tenant resolver to the resolution pipeline.
	/// </summary>
	/// <typeparam name="T">The resolver type to add.</typeparam>
	/// <param name="services">The service collection to add the resolver to.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddTenantResolver<T>(this IServiceCollection services)
		where T : class, ITenantResolver
	{
		ArgumentNullException.ThrowIfNull(services);

		services.AddScoped<ITenantResolver, T>();
		return services;
	}

	/// <summary>
	/// Adds a tenant resolver factory to the resolution pipeline.
	/// </summary>
	/// <param name="services">The service collection to add the resolver to.</param>
	/// <param name="factory">A factory function to create the resolver.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> or <paramref name="factory"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddTenantResolver(
		this IServiceCollection services,
		Func<IServiceProvider, ITenantResolver> factory)
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentNullException.ThrowIfNull(factory);

		services.AddScoped(factory);
		return services;
	}

	/// <summary>
	/// Adds a tenant store to the dependency injection container.
	/// </summary>
	/// <typeparam name="T">The store type to add.</typeparam>
	/// <param name="services">The service collection to add the store to.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddTenantStore<T>(this IServiceCollection services)
		where T : class, ITenantStore
	{
		ArgumentNullException.ThrowIfNull(services);

		services.AddScoped<ITenantStore, T>();
		return services;
	}

	/// <summary>
	/// Adds a tenant store factory to the dependency injection container.
	/// </summary>
	/// <param name="services">The service collection to add the store to.</param>
	/// <param name="factory">A factory function to create the store.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> or <paramref name="factory"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddTenantStore(
		this IServiceCollection services,
		Func<IServiceProvider, ITenantStore> factory)
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentNullException.ThrowIfNull(factory);

		services.AddScoped(factory);
		return services;
	}

	/// <summary>
	/// Adds the built-in in-memory tenant store for development and testing.
	/// </summary>
	/// <param name="services">The service collection to add the store to.</param>
	/// <param name="tenants">A dictionary of tenant IDs to tenant information.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> or <paramref name="tenants"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddInMemoryTenantStore(
		this IServiceCollection services,
		IReadOnlyDictionary<string, TenantInfo> tenants)
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentNullException.ThrowIfNull(tenants);

		services.AddScoped<ITenantStore>(_ => new InMemoryTenantStore(tenants));
		return services;
	}

	/// <summary>
	/// Adds the built-in configuration-based tenant store that reads from appsettings.
	/// </summary>
	/// <param name="services">The service collection to add the store to.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddConfigurationTenantStore(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);

		services.AddScoped<ITenantStore, ConfigurationTenantStore>();
		return services;
	}

	/// <summary>
	/// Adds the built-in subdomain tenant resolver.
	/// </summary>
	/// <param name="services">The service collection to add the resolver to.</param>
	/// <param name="ignoredSubdomains">Optional set of subdomains to skip (e.g., "www", "api"). If null, defaults to {"www", "api"}.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddSubdomainTenantResolver(
		this IServiceCollection services,
		IReadOnlySet<string>? ignoredSubdomains = null)
	{
		ArgumentNullException.ThrowIfNull(services);

		services.AddTenantResolver(_ => new SubdomainResolver(ignoredSubdomains));
		return services;
	}

	/// <summary>
	/// Adds the built-in header tenant resolver.
	/// </summary>
	/// <param name="services">The service collection to add the resolver to.</param>
	/// <param name="headerName">The name of the header to use for resolution. Default is "X-Tenant-ID".</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> or <paramref name="headerName"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddHeaderTenantResolver(
		this IServiceCollection services,
		string headerName = "X-Tenant-ID")
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentNullException.ThrowIfNull(headerName);

		services.AddTenantResolver(_ => new HeaderResolver(headerName));
		return services;
	}

	/// <summary>
	/// Adds the built-in route (path) tenant resolver.
	/// </summary>
	/// <param name="services">The service collection to add the resolver to.</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddRouteTenantResolver(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);

		services.AddTenantResolver<RouteResolver>();
		return services;
	}

	/// <summary>
	/// Adds the built-in query string tenant resolver.
	/// </summary>
	/// <param name="services">The service collection to add the resolver to.</param>
	/// <param name="parameterName">The name of the query string parameter. Default is "tenant".</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> or <paramref name="parameterName"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddQueryStringTenantResolver(
		this IServiceCollection services,
		string parameterName = "tenant")
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentNullException.ThrowIfNull(parameterName);

		services.AddTenantResolver(_ => new QueryStringResolver(parameterName));
		return services;
	}

	/// <summary>
	/// Adds the built-in claim tenant resolver.
	/// </summary>
	/// <param name="services">The service collection to add the resolver to.</param>
	/// <param name="claimType">The claim type to use for resolution. Default is "tenant_id".</param>
	/// <returns>The service collection for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> or <paramref name="claimType"/> is <see langword="null"/>.</exception>
	public static IServiceCollection AddClaimTenantResolver(
		this IServiceCollection services,
		string claimType = "tenant_id")
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentNullException.ThrowIfNull(claimType);

		services.AddTenantResolver(_ => new ClaimResolver(claimType));
		return services;
	}
}

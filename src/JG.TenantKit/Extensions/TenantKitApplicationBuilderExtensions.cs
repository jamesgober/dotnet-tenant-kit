namespace Microsoft.AspNetCore.Builder;

/// <summary>
/// Extension methods for configuring the TenantKit middleware.
/// </summary>
public static class TenantKitApplicationBuilderExtensions
{
	/// <summary>
	/// Adds the tenant resolution middleware to the request pipeline.
	/// This middleware should be registered early, before authentication and routing.
	/// </summary>
	/// <param name="app">The application builder.</param>
	/// <returns>The application builder for method chaining.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="app"/> is <see langword="null"/>.</exception>
	public static IApplicationBuilder UseTenantResolution(this IApplicationBuilder app)
	{
		ArgumentNullException.ThrowIfNull(app);

		app.UseMiddleware<TenantResolutionMiddleware>();
		return app;
	}
}

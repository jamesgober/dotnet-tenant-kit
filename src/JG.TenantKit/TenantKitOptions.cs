namespace JG.TenantKit;

/// <summary>
/// Configures tenant resolution behavior and caching.
/// </summary>
public sealed class TenantKitOptions
{
	/// <summary>
	/// Gets or sets the fallback tenant ID used when no tenant can be resolved from the request.
	/// Set to <see langword="null"/> to require explicit tenant resolution (default behavior).
	/// </summary>
	public string? FallbackTenantId { get; set; }

	/// <summary>
	/// Gets or sets the duration to cache resolved tenant information per request.
	/// Default is 5 minutes.
	/// </summary>
	public TimeSpan CacheTtl { get; set; } = TimeSpan.FromMinutes(5);

	/// <summary>
	/// Gets or sets a value indicating whether tenant resolution is required.
	/// If <see langword="true"/>, requests without a resolved tenant return 400/403.
	/// If <see langword="false"/>, requests can proceed without a tenant (fallback to <see cref="FallbackTenantId"/>).
	/// Default is <see langword="true"/>.
	/// </summary>
	public bool RequireResolution { get; set; } = true;

	/// <summary>
	/// Gets or sets the header name used for tenant resolution via the header resolver.
	/// Default is "X-Tenant-ID".
	/// </summary>
	public string TenantHeaderName { get; set; } = "X-Tenant-ID";

	/// <summary>
	/// Gets or sets the claim type used for tenant resolution via the claim resolver.
	/// Default is "tenant_id".
	/// </summary>
	public string TenantClaimType { get; set; } = "tenant_id";

	/// <summary>
	/// Validates the configuration options.
	/// </summary>
	/// <exception cref="InvalidOperationException">Thrown when configuration is invalid.</exception>
	public void Validate()
	{
		if (CacheTtl < TimeSpan.Zero)
		{
			throw new InvalidOperationException("CacheTtl must be greater than or equal to zero.");
		}

		if (string.IsNullOrWhiteSpace(TenantHeaderName))
		{
			throw new InvalidOperationException("TenantHeaderName cannot be null or whitespace.");
		}

		if (string.IsNullOrWhiteSpace(TenantClaimType))
		{
			throw new InvalidOperationException("TenantClaimType cannot be null or whitespace.");
		}
	}
}

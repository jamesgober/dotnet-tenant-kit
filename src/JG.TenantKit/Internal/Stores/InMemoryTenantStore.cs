namespace JG.TenantKit.Internal.Stores;

/// <summary>
/// In-memory tenant store for development and testing.
/// </summary>
internal sealed class InMemoryTenantStore : ITenantStore
{
	private readonly Dictionary<string, TenantInfo> _tenants;

	public InMemoryTenantStore(IReadOnlyDictionary<string, TenantInfo> tenants)
	{
		ArgumentNullException.ThrowIfNull(tenants);

		// Wrap in a case-insensitive dictionary to guarantee case-insensitive lookups
		_tenants = new Dictionary<string, TenantInfo>(tenants, StringComparer.OrdinalIgnoreCase);
	}

	public ValueTask<TenantInfo?> GetByIdAsync(string tenantId, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			throw new ArgumentException("Tenant ID cannot be null or whitespace.", nameof(tenantId));
		}

		_tenants.TryGetValue(tenantId, out var tenant);
		return new ValueTask<TenantInfo?>(tenant);
	}
}

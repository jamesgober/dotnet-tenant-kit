namespace JG.TenantKit.Internal.Resolvers;

/// <summary>
/// Default implementation of <see cref="ITenantDatabaseResolver"/> that reads connection strings from <see cref="ITenantStore"/>.
/// </summary>
internal sealed class TenantDatabaseResolver : ITenantDatabaseResolver
{
	private readonly ITenantStore _tenantStore;

	public TenantDatabaseResolver(ITenantStore tenantStore)
	{
		_tenantStore = tenantStore ?? throw new ArgumentNullException(nameof(tenantStore));
	}

	public async ValueTask<string?> GetConnectionStringAsync(string tenantId, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			throw new ArgumentException("Tenant ID cannot be null or whitespace.", nameof(tenantId));
		}

		var tenantInfo = await _tenantStore.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
		return tenantInfo?.ConnectionString;
	}
}

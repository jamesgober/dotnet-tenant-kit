namespace JG.TenantKit.Abstractions;

/// <summary>
/// Resolves the database connection string for the current tenant.
/// </summary>
public interface ITenantDatabaseResolver
{
	/// <summary>
	/// Gets the connection string for the specified tenant.
	/// </summary>
	/// <param name="tenantId">The tenant identifier.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// A task representing the asynchronous operation. The task result contains the connection string,
	/// or <see langword="null"/> if the tenant has no dedicated connection string.
	/// </returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="tenantId"/> is <see langword="null"/> or whitespace.</exception>
	ValueTask<string?> GetConnectionStringAsync(string tenantId, CancellationToken cancellationToken = default);
}

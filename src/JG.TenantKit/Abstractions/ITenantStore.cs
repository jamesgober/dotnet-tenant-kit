namespace JG.TenantKit.Abstractions;

/// <summary>
/// Defines a store for retrieving tenant information by identifier.
/// </summary>
public interface ITenantStore
{
	/// <summary>
	/// Retrieves tenant information by identifier.
	/// </summary>
	/// <param name="tenantId">The tenant identifier to look up.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// A task representing the asynchronous operation. The task result contains the tenant information,
	/// or <see langword="null"/> if the tenant was not found.
	/// </returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="tenantId"/> is <see langword="null"/> or whitespace.</exception>
	ValueTask<TenantInfo?> GetByIdAsync(string tenantId, CancellationToken cancellationToken = default);
}

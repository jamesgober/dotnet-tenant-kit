namespace JG.TenantKit.Abstractions;

/// <summary>
/// Defines a strategy for resolving the tenant identifier from an HTTP request.
/// </summary>
public interface ITenantResolver
{
	/// <summary>
	/// Attempts to resolve the tenant identifier from the provided HTTP context.
	/// </summary>
	/// <param name="context">The HTTP context from the current request.</param>
	/// <param name="cancellationToken">A token to cancel the resolution operation.</param>
	/// <returns>
	/// A task that represents the asynchronous operation. The task result contains the resolved tenant ID,
	/// or <see langword="null"/> if the resolver could not determine the tenant.
	/// </returns>
	/// <remarks>
	/// Implementations should return <see langword="null"/> if they cannot resolve a tenant,
	/// allowing the resolution pipeline to try the next resolver.
	/// This operation is called on every request, so performance is critical.
	/// </remarks>
	ValueTask<string?> ResolveAsync(HttpContext context, CancellationToken cancellationToken = default);
}

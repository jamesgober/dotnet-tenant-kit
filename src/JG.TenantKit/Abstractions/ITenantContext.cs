namespace JG.TenantKit.Abstractions;

/// <summary>
/// Provides information about the current tenant resolved from the HTTP request context.
/// </summary>
public interface ITenantContext
{
	/// <summary>
	/// Gets the unique identifier of the resolved tenant.
	/// </summary>
	string TenantId { get; }

	/// <summary>
	/// Gets a value indicating whether a tenant has been successfully resolved.
	/// </summary>
	bool IsResolved { get; }

	/// <summary>
	/// Gets a read-only dictionary of custom properties associated with the tenant.
	/// </summary>
	IReadOnlyDictionary<string, object> Properties { get; }
}

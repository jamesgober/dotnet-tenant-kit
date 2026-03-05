namespace JG.TenantKit.Abstractions;

/// <summary>
/// Represents information about a tenant in the system.
/// </summary>
/// <param name="TenantId">The unique identifier of the tenant.</param>
/// <param name="DisplayName">A user-friendly display name for the tenant.</param>
/// <param name="IsEnabled">Indicates whether the tenant is active and can be used.</param>
/// <param name="ConnectionString">Optional database connection string specific to this tenant. If null, uses shared connection.</param>
/// <param name="Properties">Custom properties associated with the tenant.</param>
public record TenantInfo(
	string TenantId,
	string DisplayName,
	bool IsEnabled,
	string? ConnectionString = null,
	IReadOnlyDictionary<string, object>? Properties = null)
{
	/// <summary>
	/// Gets the properties dictionary, or an empty dictionary if none were provided.
	/// </summary>
	public IReadOnlyDictionary<string, object> PropertiesOrEmpty => Properties ?? new Dictionary<string, object>();
}

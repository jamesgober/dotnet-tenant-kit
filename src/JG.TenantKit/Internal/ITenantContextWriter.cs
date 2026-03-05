namespace JG.TenantKit.Internal;

/// <summary>
/// Internal interface for writing to tenant context during resolution.
/// </summary>
internal interface ITenantContextWriter : ITenantContext
{
	/// <summary>
	/// Resolves the tenant with the specified tenant ID.
	/// </summary>
	/// <param name="tenantId">The tenant identifier to resolve.</param>
	void ResolveTenant(string tenantId);

	/// <summary>
	/// Sets custom properties on the tenant context.
	/// </summary>
	/// <param name="properties">Properties to set. Null is ignored.</param>
	void SetProperties(IReadOnlyDictionary<string, object>? properties);

	/// <summary>
	/// Sets a single property on the tenant context.
	/// </summary>
	/// <param name="key">The property key.</param>
	/// <param name="value">The property value.</param>
	void SetProperty(string key, object value);
}

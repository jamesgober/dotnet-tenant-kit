namespace JG.TenantKit.Internal;

/// <summary>
/// Internal implementation of <see cref="ITenantContext"/>.
/// </summary>
internal sealed class TenantContext : ITenantContextWriter
{
	private readonly Dictionary<string, object> _properties;

	public string TenantId { get; private set; } = string.Empty;

	public bool IsResolved { get; private set; }

	public IReadOnlyDictionary<string, object> Properties => _properties;

	public TenantContext()
	{
		_properties = new Dictionary<string, object>();
	}

	public void ResolveTenant(string tenantId)
	{
		TenantId = tenantId ?? string.Empty;
		IsResolved = !string.IsNullOrWhiteSpace(tenantId);
	}

	public void SetProperty(string key, object value)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentException("Property key cannot be null or whitespace.", nameof(key));
		}

		_properties[key] = value ?? throw new ArgumentNullException(nameof(value));
	}

	public void SetProperties(IReadOnlyDictionary<string, object>? properties)
	{
		if (properties == null)
		{
			return;
		}

		foreach (var kvp in properties)
		{
			_properties[kvp.Key] = kvp.Value;
		}
	}
}

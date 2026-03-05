namespace JG.TenantKit.Internal.Stores;

/// <summary>
/// Tenant store that reads from application configuration (appsettings.json).
/// </summary>
internal sealed class ConfigurationTenantStore : ITenantStore
{
	private readonly IConfiguration _configuration;

	public ConfigurationTenantStore(IConfiguration configuration)
	{
		_configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
	}

	public ValueTask<TenantInfo?> GetByIdAsync(string tenantId, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			throw new ArgumentException("Tenant ID cannot be null or whitespace.", nameof(tenantId));
		}

		var section = _configuration.GetSection($"Tenants:{tenantId}");

		if (!section.Exists())
		{
			return new ValueTask<TenantInfo?>(result: null);
		}

		var displayName = section["DisplayName"] ?? tenantId;
		
		// IsEnabled defaults to true. Only explicitly "false" disables the tenant.
		// Unparseable values default to true.
		bool isEnabled = !bool.TryParse(section["IsEnabled"], out var enabled) || enabled;
		
		var connectionString = section["ConnectionString"];

		var propertiesSection = section.GetSection("Properties");
		IReadOnlyDictionary<string, object>? properties = null;

		if (propertiesSection.Exists())
		{
			var props = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			foreach (var child in propertiesSection.GetChildren())
			{
				props[child.Key] = child.Value ?? string.Empty;
			}

			properties = props;
		}

		var tenant = new TenantInfo(tenantId, displayName, isEnabled, connectionString, properties);
		return new ValueTask<TenantInfo?>(tenant);
	}
}

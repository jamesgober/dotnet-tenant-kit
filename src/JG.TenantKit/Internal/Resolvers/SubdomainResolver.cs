namespace JG.TenantKit.Internal.Resolvers;

/// <summary>
/// Resolves tenant ID from the first subdomain segment.
/// Example: tenant.example.com → "tenant"
/// </summary>
internal sealed class SubdomainResolver : ITenantResolver
{
	private static readonly IReadOnlySet<string> DefaultIgnoredSubdomains = new HashSet<string>(
		new[] { "www", "api" },
		StringComparer.OrdinalIgnoreCase);

	private readonly IReadOnlySet<string> _ignoredSubdomains;

	public SubdomainResolver(IReadOnlySet<string>? ignoredSubdomains = null)
	{
		_ignoredSubdomains = ignoredSubdomains ?? DefaultIgnoredSubdomains;
	}

	public ValueTask<string?> ResolveAsync(HttpContext context, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(context);

		var host = context.Request.Host.Host;

		if (string.IsNullOrWhiteSpace(host))
		{
			return new ValueTask<string?>(result: null);
		}

		// Split on dots and take first segment if there are multiple
		var parts = host.Split('.');
		if (parts.Length > 1)
		{
			var subdomain = parts[0];
			if (!string.IsNullOrWhiteSpace(subdomain) && !_ignoredSubdomains.Contains(subdomain))
			{
				return new ValueTask<string?>(subdomain);
			}
		}

		return new ValueTask<string?>(result: null);
	}
}

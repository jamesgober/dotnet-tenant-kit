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

		// Split on dots
		var parts = host.Split('.');
		
		// Require at least 3 parts for a real subdomain (subdomain.domain.tld)
		// Examples: "example.com" = 2 parts (no subdomain), "tenant.example.com" = 3 parts (has subdomain)
		if (parts.Length < 3)
		{
			return new ValueTask<string?>(result: null);
		}

		var firstSegment = parts[0];

		// Skip if empty or all digits (IP address detection)
		if (string.IsNullOrWhiteSpace(firstSegment) || AllDigits(firstSegment))
		{
			return new ValueTask<string?>(result: null);
		}

		// Skip if in ignored set
		if (_ignoredSubdomains.Contains(firstSegment))
		{
			return new ValueTask<string?>(result: null);
		}

		return new ValueTask<string?>(firstSegment);
	}

	private static bool AllDigits(string value)
	{
		foreach (char c in value)
		{
			if (!char.IsDigit(c))
			{
				return false;
			}
		}
		return true;
	}
}

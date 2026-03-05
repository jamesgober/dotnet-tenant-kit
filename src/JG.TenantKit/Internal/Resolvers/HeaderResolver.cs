namespace JG.TenantKit.Internal.Resolvers;

/// <summary>
/// Resolves tenant ID from an HTTP header.
/// </summary>
internal sealed class HeaderResolver : ITenantResolver
{
	private readonly string _headerName;

	public HeaderResolver(string headerName = "X-Tenant-ID")
	{
		_headerName = headerName ?? throw new ArgumentNullException(nameof(headerName));
	}

	public ValueTask<string?> ResolveAsync(HttpContext context, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(context);

		if (context.Request.Headers.TryGetValue(_headerName, out var value))
		{
			var tenantId = value.ToString();
			if (!string.IsNullOrWhiteSpace(tenantId))
			{
				return new ValueTask<string?>(tenantId);
			}
		}

		return new ValueTask<string?>(result: null);
	}
}

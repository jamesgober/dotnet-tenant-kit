namespace JG.TenantKit.Internal.Resolvers;

/// <summary>
/// Resolves tenant ID from the first path segment.
/// Example: /acme/api/resource → "acme"
/// </summary>
internal sealed class RouteResolver : ITenantResolver
{
	public ValueTask<string?> ResolveAsync(HttpContext context, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(context);

		var path = context.Request.Path.Value;

		if (string.IsNullOrWhiteSpace(path) || path == "/")
		{
			return new ValueTask<string?>(result: null);
		}

		// Remove leading slash and split
		var segments = path.TrimStart('/').Split('/');

		if (segments.Length > 0)
		{
			var firstSegment = segments[0];
			if (!string.IsNullOrWhiteSpace(firstSegment))
			{
				return new ValueTask<string?>(firstSegment);
			}
		}

		return new ValueTask<string?>(result: null);
	}
}

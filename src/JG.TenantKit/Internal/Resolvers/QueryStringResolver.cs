namespace JG.TenantKit.Internal.Resolvers;

/// <summary>
/// Resolves tenant ID from a query string parameter.
/// Example: ?tenant=acme → "acme"
/// </summary>
internal sealed class QueryStringResolver : ITenantResolver
{
	private const string DefaultQueryParamName = "tenant";

	private readonly string _parameterName;

	public QueryStringResolver(string parameterName = DefaultQueryParamName)
	{
		_parameterName = parameterName ?? throw new ArgumentNullException(nameof(parameterName));
	}

	public ValueTask<string?> ResolveAsync(HttpContext context, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(context);

		if (context.Request.Query.TryGetValue(_parameterName, out var value))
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

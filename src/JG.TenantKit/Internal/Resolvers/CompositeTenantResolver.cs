namespace JG.TenantKit.Internal.Resolvers;

/// <summary>
/// Composite resolver that tries multiple resolvers in order, returning the first non-null result.
/// </summary>
internal sealed class CompositeTenantResolver : ITenantResolver
{
	private readonly ITenantResolver[] _resolvers;

	public CompositeTenantResolver(params ITenantResolver[] resolvers)
	{
		if (resolvers == null || resolvers.Length == 0)
		{
			throw new ArgumentException("At least one resolver must be provided.", nameof(resolvers));
		}

		_resolvers = resolvers;
	}

	public async ValueTask<string?> ResolveAsync(HttpContext context, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(context);

		foreach (var resolver in _resolvers)
		{
			var result = await resolver.ResolveAsync(context, cancellationToken).ConfigureAwait(false);
			if (!string.IsNullOrWhiteSpace(result))
			{
				return result;
			}
		}

		return null;
	}
}

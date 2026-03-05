namespace JG.TenantKit.Internal.Resolvers;

/// <summary>
/// Resolves tenant ID from a JWT claim on the authenticated user.
/// </summary>
internal sealed class ClaimResolver : ITenantResolver
{
	private readonly string _claimType;

	public ClaimResolver(string claimType = "tenant_id")
	{
		_claimType = claimType ?? throw new ArgumentNullException(nameof(claimType));
	}

	public ValueTask<string?> ResolveAsync(HttpContext context, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(context);

		var user = context.User;

		if (user?.Identity?.IsAuthenticated != true)
		{
			return new ValueTask<string?>(result: null);
		}

		var claim = user.FindFirst(_claimType);
		if (claim != null && !string.IsNullOrWhiteSpace(claim.Value))
		{
			return new ValueTask<string?>(claim.Value);
		}

		return new ValueTask<string?>(result: null);
	}
}

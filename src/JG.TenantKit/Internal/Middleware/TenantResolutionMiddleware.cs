namespace JG.TenantKit.Internal.Middleware;

/// <summary>
/// Middleware that resolves the tenant from the request and populates the tenant context.
/// </summary>
internal sealed partial class TenantResolutionMiddleware
{
	private const string TenantCacheKey = "jg:tenantkit:resolved_tenant";

	private readonly RequestDelegate _next;
	private readonly ILogger<TenantResolutionMiddleware> _logger;

	public TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
	{
		_next = next ?? throw new ArgumentNullException(nameof(next));
		_logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	public async Task InvokeAsync(
		HttpContext context,
		ITenantResolver resolver,
		ITenantContext tenantContext,
		TenantKitOptions options,
		ITenantStore? store)
	{
		ArgumentNullException.ThrowIfNull(context);
		ArgumentNullException.ThrowIfNull(resolver);
		ArgumentNullException.ThrowIfNull(tenantContext);
		ArgumentNullException.ThrowIfNull(options);

		// Try to resolve the tenant
		string? resolvedTenantId = null;

		try
		{
			resolvedTenantId = await resolver.ResolveAsync(context, context.RequestAborted).ConfigureAwait(false);
		}
		catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception ex)
		{
			LogResolutionError(ex);
		}

		// Use fallback if no tenant was resolved
		if (string.IsNullOrWhiteSpace(resolvedTenantId))
		{
			if (string.IsNullOrWhiteSpace(options.FallbackTenantId))
			{
				if (options.RequireResolution)
				{
					LogTenantRequired();
					context.Response.StatusCode = StatusCodes.Status400BadRequest;
					return;
				}

				resolvedTenantId = null;
			}
			else
			{
				resolvedTenantId = options.FallbackTenantId;
			}
		}

		// Populate tenant context
		if (!string.IsNullOrWhiteSpace(resolvedTenantId))
		{
			LogTenantResolved(resolvedTenantId);

			// Use internal writer interface to populate context
			if (tenantContext is ITenantContextWriter contextWriter)
			{
				contextWriter.ResolveTenant(resolvedTenantId);

				// Fetch tenant info from store if available
				if (store != null)
				{
					try
					{
						var tenantInfo = await store.GetByIdAsync(resolvedTenantId, context.RequestAborted).ConfigureAwait(false);

						if (tenantInfo != null)
						{
							if (!tenantInfo.IsEnabled)
							{
								LogTenantDisabled(resolvedTenantId);
								context.Response.StatusCode = StatusCodes.Status403Forbidden;
								return;
							}

							contextWriter.SetProperties(tenantInfo.PropertiesOrEmpty);
						}
					}
					catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
					{
						throw;
					}
					catch (Exception ex)
					{
						LogStoreError(ex, resolvedTenantId);
					}
				}
			}

			// Cache the resolved tenant ID in HttpContext.Items
			context.Items[TenantCacheKey] = resolvedTenantId;
		}

		await _next(context).ConfigureAwait(false);
	}

	[LoggerMessage(1, LogLevel.Information, "Tenant '{TenantId}' resolved successfully.")]
	private partial void LogTenantResolved(string tenantId);

	[LoggerMessage(2, LogLevel.Warning, "Tenant resolution failed and no fallback was configured.")]
	private partial void LogTenantRequired();

	[LoggerMessage(3, LogLevel.Error, "An error occurred during tenant resolution.")]
	private partial void LogResolutionError(Exception exception);

	[LoggerMessage(4, LogLevel.Warning, "Tenant '{TenantId}' is disabled.")]
	private partial void LogTenantDisabled(string tenantId);

	[LoggerMessage(5, LogLevel.Error, "An error occurred while retrieving tenant '{TenantId}' from store.")]
	private partial void LogStoreError(Exception exception, string tenantId);
}

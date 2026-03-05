namespace JG.TenantKit.Tests;

/// <summary>
/// Tests for TenantResolutionMiddleware integration.
/// Uses NullLogger instead of NSubstitute to avoid ILogger<InternalType> proxy issues.
/// </summary>
public class TenantResolutionMiddlewareTests
{
	private static ILogger<TenantResolutionMiddleware> CreateNullLogger()
	{
		var factory = new NullLoggerFactory();
		return factory.CreateLogger<TenantResolutionMiddleware>();
	}

	[Fact]
	public async Task InvokeAsync_WithResolvedTenant_PopulatesTenantContext()
	{
		var logger = CreateNullLogger();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		var middleware = new TenantResolutionMiddleware(_ => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, null);

		// Assert
		tenantContext.IsResolved.Should().BeTrue();
		tenantContext.TenantId.Should().Be("acme");
	}

	[Fact]
	public async Task InvokeAsync_UnresolvedAndRequired_Returns400()
	{
		var logger = CreateNullLogger();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions { RequireResolution = true };

		var middleware = new TenantResolutionMiddleware(_ => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, null);

		// Assert
		context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
		tenantContext.IsResolved.Should().BeFalse();
	}

	[Fact]
	public async Task InvokeAsync_UseFallbackTenant()
	{
		var logger = CreateNullLogger();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions { FallbackTenantId = "default" };

		var middleware = new TenantResolutionMiddleware(_ => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, null);

		// Assert
		tenantContext.IsResolved.Should().BeTrue();
		tenantContext.TenantId.Should().Be("default");
	}

	[Fact]
	public async Task InvokeAsync_WithDisabledTenant_Returns403()
	{
		var logger = CreateNullLogger();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		var disabledTenant = new TenantInfo("acme", "ACME Corp", false);
		var store = new InMemoryTenantStore(new Dictionary<string, TenantInfo> { ["acme"] = disabledTenant });

		var middleware = new TenantResolutionMiddleware(_ => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, store);

		// Assert
		context.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
	}

	[Fact]
	public async Task InvokeAsync_WithEnabledTenant_Succeeds()
	{
		var logger = CreateNullLogger();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		var enabledTenant = new TenantInfo("acme", "ACME Corp", true);
		var store = new InMemoryTenantStore(new Dictionary<string, TenantInfo> { ["acme"] = enabledTenant });

		var middleware = new TenantResolutionMiddleware(_ => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, store);

		// Assert
		context.Response.StatusCode.Should().Be(StatusCodes.Status200OK);
		tenantContext.IsResolved.Should().BeTrue();
	}

	[Fact]
	public async Task InvokeAsync_WithTenantProperties_AccessibleFromContext()
	{
		var logger = CreateNullLogger();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		var properties = new Dictionary<string, object> { ["PlanType"] = "Enterprise" };
		var tenant = new TenantInfo("acme", "ACME Corp", true, null, properties);
		var store = new InMemoryTenantStore(new Dictionary<string, TenantInfo> { ["acme"] = tenant });

		var middleware = new TenantResolutionMiddleware(_ => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, store);

		// Assert
		tenantContext.Properties.Should().NotBeNull();
		tenantContext.Properties.Should().Contain(new KeyValuePair<string, object>("PlanType", "Enterprise"));
	}

	[Fact]
	public void InvokeAsync_WithNullResolver_ThrowsArgumentNullException()
	{
		var logger = CreateNullLogger();
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		var middleware = new TenantResolutionMiddleware(_ => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();

		// Act & Assert
		Func<Task> act = async () => await middleware.InvokeAsync(context, null!, tenantContext, options, null);
		act.Should().ThrowAsync<ArgumentNullException>();
	}
}

namespace JG.TenantKit.Tests;

public class TenantResolutionMiddlewareTests
{
	[Fact]
	public async Task InvokeAsync_WithResolvedTenant_PopulatesTenantContext()
	{
		// Arrange
		var logger = Substitute.For<ILogger<TenantResolutionMiddleware>>();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		var middleware = new TenantResolutionMiddleware(ctx => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, null);

		// Assert
		tenantContext.IsResolved.Should().BeTrue();
		tenantContext.TenantId.Should().Be("acme");
	}

	[Fact]
	public async Task InvokeAsync_WithUnresolvedTenantAndRequired_Returns400()
	{
		// Arrange
		var logger = Substitute.For<ILogger<TenantResolutionMiddleware>>();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions { RequireResolution = true };

		var middleware = new TenantResolutionMiddleware(ctx => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, null);

		// Assert
		context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
		tenantContext.IsResolved.Should().BeFalse();
	}

	[Fact]
	public async Task InvokeAsync_WithFallbackTenant_UseFallback()
	{
		// Arrange
		var logger = Substitute.For<ILogger<TenantResolutionMiddleware>>();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions { FallbackTenantId = "default" };

		var middleware = new TenantResolutionMiddleware(ctx => Task.CompletedTask, logger);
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
		// Arrange
		var logger = Substitute.For<ILogger<TenantResolutionMiddleware>>();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		var store = Substitute.For<ITenantStore>();
		var disabledTenant = new TenantInfo("acme", "ACME", false);
		store.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(disabledTenant));

		var middleware = new TenantResolutionMiddleware(ctx => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, store);

		// Assert
		context.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
	}

	[Fact]
	public async Task InvokeAsync_WithEnabledTenant_PopulatesTenantContextWithProperties()
	{
		// Arrange
		var logger = Substitute.For<ILogger<TenantResolutionMiddleware>>();
		var resolver = new HeaderResolver("X-Tenant-ID");
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		var store = Substitute.For<ITenantStore>();
		var properties = new Dictionary<string, object> { ["Feature"] = "enabled" };
		var tenant = new TenantInfo("acme", "ACME", true, null, properties);
		store.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var middleware = new TenantResolutionMiddleware(ctx => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		// Act
		await middleware.InvokeAsync(context, resolver, tenantContext, options, store);

		// Assert
		tenantContext.IsResolved.Should().BeTrue();
		tenantContext.Properties.Should().ContainKey("Feature");
		tenantContext.Properties["Feature"].Should().Be("enabled");
	}

	[Fact]
	public void InvokeAsync_WithNullResolver_ThrowsArgumentNullException()
	{
		// Arrange
		var logger = Substitute.For<ILogger<TenantResolutionMiddleware>>();
		var middleware = new TenantResolutionMiddleware(ctx => Task.CompletedTask, logger);
		var context = new DefaultHttpContext();
		var tenantContext = new TenantContext();
		var options = new TenantKitOptions();

		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(
			() => middleware.InvokeAsync(context, null!, tenantContext, options, null).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("resolver");
	}
}

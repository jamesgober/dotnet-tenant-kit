namespace JG.TenantKit.Tests;

public class CompositeTenantResolverTests
{
	[Fact]
	public async Task ResolveAsync_WithFirstResolverMatching_ReturnsFirstMatch()
	{
		// Arrange
		var resolver1 = new HeaderResolver("X-Tenant-ID");
		var resolver2 = new RouteResolver();

		var composite = new CompositeTenantResolver(resolver1, resolver2);
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "from-header";
		context.Request.Path = "/from-route";

		// Act
		var result = await composite.ResolveAsync(context);

		// Assert
		result.Should().Be("from-header");
	}

	[Fact]
	public async Task ResolveAsync_WithSecondResolverMatching_ReturnsSecondMatch()
	{
		// Arrange
		var resolver1 = new HeaderResolver("X-Tenant-ID");
		var resolver2 = new RouteResolver();

		var composite = new CompositeTenantResolver(resolver1, resolver2);
		var context = new DefaultHttpContext();
		context.Request.Path = "/from-route";

		// Act
		var result = await composite.ResolveAsync(context);

		// Assert
		result.Should().Be("from-route");
	}

	[Fact]
	public async Task ResolveAsync_WithNoResolverMatching_ReturnsNull()
	{
		// Arrange
		var resolver1 = new HeaderResolver("X-Tenant-ID");
		var resolver2 = new RouteResolver();

		var composite = new CompositeTenantResolver(resolver1, resolver2);
		var context = new DefaultHttpContext();

		// Act
		var result = await composite.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public void Constructor_WithNoResolvers_ThrowsArgumentException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => new CompositeTenantResolver());
		ex.ParamName.Should().Be("resolvers");
	}

	[Fact]
	public void Constructor_WithNullResolversArray_ThrowsArgumentException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => new CompositeTenantResolver(null!));
		ex.ParamName.Should().Be("resolvers");
	}

	[Fact]
	public void ResolveAsync_WithNullContext_ThrowsArgumentNullException()
	{
		// Arrange
		var composite = new CompositeTenantResolver(new SubdomainResolver());

		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => composite.ResolveAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("context");
	}
}

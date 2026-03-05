namespace JG.TenantKit.Tests;

public class RouteResolverTests
{
	[Fact]
	public async Task ResolveAsync_WithValidFirstSegment_ReturnsTenantId()
	{
		// Arrange
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = "/acme/api/resource";

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("acme");
	}

	[Fact]
	public async Task ResolveAsync_WithSingleSegment_ReturnsTenantId()
	{
		// Arrange
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = "/acme";

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("acme");
	}

	[Fact]
	public async Task ResolveAsync_WithRootPath_ReturnsNull()
	{
		// Arrange
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = "/";

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithEmptyPath_ReturnsNull()
	{
		// Arrange
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = string.Empty;

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public void ResolveAsync_WithNullContext_ThrowsArgumentNullException()
	{
		// Arrange
		var resolver = new RouteResolver();

		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => resolver.ResolveAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("context");
	}
}

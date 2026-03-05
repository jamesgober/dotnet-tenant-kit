namespace JG.TenantKit.Tests;

public class QueryStringResolverTests
{
	[Fact]
	public async Task ResolveAsync_WithValidQueryString_ReturnsTenantId()
	{
		// Arrange
		var resolver = new QueryStringResolver("tenant");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?tenant=acme");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("acme");
	}

	[Fact]
	public async Task ResolveAsync_WithMissingParameter_ReturnsNull()
	{
		// Arrange
		var resolver = new QueryStringResolver("tenant");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?other=value");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithEmptyParameter_ReturnsNull()
	{
		// Arrange
		var resolver = new QueryStringResolver("tenant");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?tenant=");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithCustomParameterName_ReturnsTenantId()
	{
		// Arrange
		var resolver = new QueryStringResolver("org");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?org=custom");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("custom");
	}

	[Fact]
	public void ResolveAsync_WithNullContext_ThrowsArgumentNullException()
	{
		// Arrange
		var resolver = new QueryStringResolver("tenant");

		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => resolver.ResolveAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("context");
	}

	[Fact]
	public void Constructor_WithNullParameterName_ThrowsArgumentNullException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => new QueryStringResolver(null!));
		ex.ParamName.Should().Be("parameterName");
	}
}

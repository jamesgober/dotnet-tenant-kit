namespace JG.TenantKit.Tests;

public class SubdomainResolverTests
{
	[Fact]
	public async Task ResolveAsync_WithValidSubdomain_ReturnsSubdomain()
	{
		// Arrange
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("tenant.example.com");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("tenant");
	}

	[Fact]
	public async Task ResolveAsync_WithWwwSubdomain_ReturnsNull()
	{
		// Arrange
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("www.example.com");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithApiSubdomain_ReturnsNull()
	{
		// Arrange
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("api.example.com");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithSinglePartHost_ReturnsNull()
	{
		// Arrange
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("localhost");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithNullHost_ReturnsNull()
	{
		// Arrange
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = default;

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public void ResolveAsync_WithNullContext_ThrowsArgumentNullException()
	{
		// Arrange
		var resolver = new SubdomainResolver();

		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => resolver.ResolveAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("context");
	}
}

namespace JG.TenantKit.Tests;

public class HeaderResolverTests
{
	[Fact]
	public async Task ResolveAsync_WithValidHeader_ReturnsTenantId()
	{
		// Arrange
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("acme");
	}

	[Fact]
	public async Task ResolveAsync_WithMissingHeader_ReturnsNull()
	{
		// Arrange
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithEmptyHeader_ReturnsNull()
	{
		// Arrange
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = string.Empty;

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithCustomHeaderName_ReturnsTenantId()
	{
		// Arrange
		var resolver = new HeaderResolver("X-Custom-Tenant");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Custom-Tenant"] = "custom-tenant";

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("custom-tenant");
	}

	[Fact]
	public void ResolveAsync_WithNullContext_ThrowsArgumentNullException()
	{
		// Arrange
		var resolver = new HeaderResolver("X-Tenant-ID");

		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => resolver.ResolveAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("context");
	}

	[Fact]
	public void Constructor_WithNullHeaderName_ThrowsArgumentNullException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => new HeaderResolver(null!));
		ex.ParamName.Should().Be("headerName");
	}
}

namespace JG.TenantKit.Tests;

public class ClaimResolverTests
{
	[Fact]
	public async Task ResolveAsync_WithValidClaim_ReturnsTenantId()
	{
		// Arrange
		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext();
		var claims = new[] { new Claim("tenant_id", "acme") };
		var identity = new ClaimsIdentity(claims);
		context.User = new ClaimsPrincipal(identity);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("acme");
	}

	[Fact]
	public async Task ResolveAsync_WithMissingClaim_ReturnsNull()
	{
		// Arrange
		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext();
		var claims = new[] { new Claim("other_claim", "value") };
		var identity = new ClaimsIdentity(claims);
		context.User = new ClaimsPrincipal(identity);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithUnauthenticatedUser_ReturnsNull()
	{
		// Arrange
		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext();
		context.User = new ClaimsPrincipal();

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithEmptyClaimValue_ReturnsNull()
	{
		// Arrange
		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext();
		var claims = new[] { new Claim("tenant_id", string.Empty) };
		var identity = new ClaimsIdentity(claims, "test");
		context.User = new ClaimsPrincipal(identity);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ResolveAsync_WithCustomClaimType_ReturnsTenantId()
	{
		// Arrange
		var resolver = new ClaimResolver("custom_tenant");
		var context = new DefaultHttpContext();
		var claims = new[] { new Claim("custom_tenant", "custom-value") };
		var identity = new ClaimsIdentity(claims, "test");
		context.User = new ClaimsPrincipal(identity);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("custom-value");
	}

	[Fact]
	public void ResolveAsync_WithNullContext_ThrowsArgumentNullException()
	{
		// Arrange
		var resolver = new ClaimResolver("tenant_id");

		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => resolver.ResolveAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("context");
	}

	[Fact]
	public void Constructor_WithNullClaimType_ThrowsArgumentNullException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => new ClaimResolver(null!));
		ex.ParamName.Should().Be("claimType");
	}
}

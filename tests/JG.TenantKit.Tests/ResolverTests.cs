namespace JG.TenantKit.Tests;

/// <summary>
/// Comprehensive tests for all tenant resolvers with detailed scenarios.
/// </summary>
public class ResolverTests
{
	#region SubdomainResolver

	[Theory]
	[InlineData("tenant.example.com", "tenant")]
	[InlineData("acme.example.com", "acme")]
	[InlineData("my-org.example.co.uk", "my-org")]
	public async Task SubdomainResolver_WithValidSubdomain_ResolvesSubdomain(string host, string expectedTenant)
	{
		// Arrange
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString(host);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be(expectedTenant);
	}

	[Theory]
	[InlineData("www.example.com")]
	[InlineData("api.example.com")]
	public async Task SubdomainResolver_WithIgnoredSubdomain_ReturnsNull(string host)
	{
		// Arrange
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString(host);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Theory]
	[InlineData("example.com")]
	[InlineData("192.168.1.1")]
	[InlineData("localhost")]
	public async Task SubdomainResolver_WithoutSubdomain_ReturnsNull(string host)
	{
		// Arrange
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString(host);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task SubdomainResolver_WithEmptyHost_ReturnsNull()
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
	public async Task SubdomainResolver_WithCustomIgnoredSubdomains_SkipsCustomList()
	{
		// Arrange
		var ignoredSubdomains = new HashSet<string> { "staging", "test" };
		var resolver = new SubdomainResolver(ignoredSubdomains);
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("staging.example.com");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task SubdomainResolver_WithCustomIgnoredSubdomains_ResolvesNonIgnored()
	{
		// Arrange
		var ignoredSubdomains = new HashSet<string> { "staging" };
		var resolver = new SubdomainResolver(ignoredSubdomains);
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("tenant.example.com");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("tenant");
	}

	#endregion

	#region HeaderResolver

	[Fact]
	public async Task HeaderResolver_WithValidHeader_ResolvesValue()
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
	public async Task HeaderResolver_WithMissingHeader_ReturnsNull()
	{
		// Arrange
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	[InlineData("\t")]
	public async Task HeaderResolver_WithEmptyOrWhitespaceHeader_ReturnsNull(string headerValue)
	{
		// Arrange
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = headerValue;

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task HeaderResolver_WithCustomHeaderName_ResolvesFromCustomHeader()
	{
		// Arrange
		var resolver = new HeaderResolver("X-Custom-Org");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Custom-Org"] = "custom-tenant";

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("custom-tenant");
	}

	#endregion

	#region RouteResolver

	[Theory]
	[InlineData("/acme/api/resource", "acme")]
	[InlineData("/tenant/endpoint", "tenant")]
	[InlineData("/org", "org")]
	public async Task RouteResolver_WithValidFirstSegment_ResolvesSegment(string path, string expectedTenant)
	{
		// Arrange
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = path;

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be(expectedTenant);
	}

	[Theory]
	[InlineData("/")]
	[InlineData("")]
	public async Task RouteResolver_WithRootOrEmptyPath_ReturnsNull(string path)
	{
		// Arrange
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = path;

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	#endregion

	#region QueryStringResolver

	[Fact]
	public async Task QueryStringResolver_WithValidQueryParameter_ResolvesValue()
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
	public async Task QueryStringResolver_WithMissingParameter_ReturnsNull()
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
	public async Task QueryStringResolver_WithEmptyParameterValue_ReturnsNull()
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
	public async Task QueryStringResolver_WithCustomParameterName_ResolvesFromCustomParameter()
	{
		// Arrange
		var resolver = new QueryStringResolver("org");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?org=acme");

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("acme");
	}

	#endregion

	#region ClaimResolver

	[Fact]
	public async Task ClaimResolver_WithAuthenticatedUserAndClaim_ResolvesFromClaim()
	{
		// Arrange
		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext();
		var claims = new[] { new Claim("tenant_id", "acme") };
		var identity = new ClaimsIdentity(claims, "test");
		context.User = new ClaimsPrincipal(identity);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("acme");
	}

	[Fact]
	public async Task ClaimResolver_WithAuthenticatedUserWithoutClaim_ReturnsNull()
	{
		// Arrange
		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext();
		var claims = new[] { new Claim("other_claim", "value") };
		var identity = new ClaimsIdentity(claims, "test");
		context.User = new ClaimsPrincipal(identity);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ClaimResolver_WithUnauthenticatedUser_ReturnsNull()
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

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public async Task ClaimResolver_WithEmptyOrWhitespaceClaim_ReturnsNull(string claimValue)
	{
		// Arrange
		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext();
		var claims = new[] { new Claim("tenant_id", claimValue) };
		var identity = new ClaimsIdentity(claims, "test");
		context.User = new ClaimsPrincipal(identity);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task ClaimResolver_WithCustomClaimType_ResolvesFromCustomClaim()
	{
		// Arrange
		var resolver = new ClaimResolver("org_id");
		var context = new DefaultHttpContext();
		var claims = new[] { new Claim("org_id", "custom-org") };
		var identity = new ClaimsIdentity(claims, "test");
		context.User = new ClaimsPrincipal(identity);

		// Act
		var result = await resolver.ResolveAsync(context);

		// Assert
		result.Should().Be("custom-org");
	}

	#endregion

	#region CompositeTenantResolver

	[Fact]
	public async Task CompositeTenantResolver_FirstResolverMatches_ReturnsFirstResult()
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
	public async Task CompositeTenantResolver_FirstReturnsNull_TriesSecond()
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
	public async Task CompositeTenantResolver_AllReturnNull_ReturnsNull()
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

	#endregion
}

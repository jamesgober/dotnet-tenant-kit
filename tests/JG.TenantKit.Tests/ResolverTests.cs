namespace JG.TenantKit.Tests;

/// <summary>
/// Comprehensive tests for all tenant resolvers in isolation.
/// </summary>
public class ResolverTests
{
	#region SubdomainResolver

	[Theory]
	[InlineData("tenant.example.com", "tenant")]
	[InlineData("acme.example.com", "acme")]
	[InlineData("my-org.example.co.uk", "my-org")]
	public async Task SubdomainResolver_WithValidSubdomain_ReturnsSubdomain(string host, string expectedTenant)
	{
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString(host);

		var result = await resolver.ResolveAsync(context);

		result.Should().Be(expectedTenant);
	}

	[Fact]
	public async Task SubdomainResolver_WithWwwSubdomain_ReturnsNull()
	{
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("www.example.com");

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task SubdomainResolver_WithApiSubdomain_ReturnsNull()
	{
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("api.example.com");

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task SubdomainResolver_WithBaredomainTwoParts_ReturnsNull()
	{
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("example.com");

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task SubdomainResolver_WithIPAddress_ReturnsNull()
	{
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("192.168.1.1");

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task SubdomainResolver_WithEmptyHost_ReturnsNull()
	{
		var resolver = new SubdomainResolver();
		var context = new DefaultHttpContext();
		context.Request.Host = default;

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task SubdomainResolver_WithCustomIgnoredSubdomains_SkipsCustom()
	{
		var ignoredSubdomains = new HashSet<string> { "staging" };
		var resolver = new SubdomainResolver(ignoredSubdomains);
		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("staging.example.com");

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	#endregion

	#region HeaderResolver

	[Fact]
	public async Task HeaderResolver_WithPresentHeader_ReturnsTenantId()
	{
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";

		var result = await resolver.ResolveAsync(context);

		result.Should().Be("acme");
	}

	[Fact]
	public async Task HeaderResolver_WithMissingHeader_ReturnsNull()
	{
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task HeaderResolver_WithEmptyHeader_ReturnsNull()
	{
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = string.Empty;

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task HeaderResolver_WithWhitespaceHeader_ReturnsNull()
	{
		var resolver = new HeaderResolver("X-Tenant-ID");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "   ";

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task HeaderResolver_WithCustomHeaderName_ReturnsTenantId()
	{
		var resolver = new HeaderResolver("X-Org-ID");
		var context = new DefaultHttpContext();
		context.Request.Headers["X-Org-ID"] = "beta";

		var result = await resolver.ResolveAsync(context);

		result.Should().Be("beta");
	}

	#endregion

	#region RouteResolver

	[Fact]
	public async Task RouteResolver_WithMultiSegmentPath_ReturnsFirstSegment()
	{
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = "/acme/api/orders";

		var result = await resolver.ResolveAsync(context);

		result.Should().Be("acme");
	}

	[Fact]
	public async Task RouteResolver_WithRootPath_ReturnsNull()
	{
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = "/";

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task RouteResolver_WithEmptyPath_ReturnsNull()
	{
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = string.Empty;

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task RouteResolver_WithSingleSegment_ReturnsSegment()
	{
		var resolver = new RouteResolver();
		var context = new DefaultHttpContext();
		context.Request.Path = "/onlyonesegment";

		var result = await resolver.ResolveAsync(context);

		result.Should().Be("onlyonesegment");
	}

	#endregion

	#region QueryStringResolver

	[Fact]
	public async Task QueryStringResolver_WithPresentParam_ReturnsTenantId()
	{
		var resolver = new QueryStringResolver("tenant");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?tenant=acme");

		var result = await resolver.ResolveAsync(context);

		result.Should().Be("acme");
	}

	[Fact]
	public async Task QueryStringResolver_WithMissingParam_ReturnsNull()
	{
		var resolver = new QueryStringResolver("tenant");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?other=value");

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task QueryStringResolver_WithEmptyParamValue_ReturnsNull()
	{
		var resolver = new QueryStringResolver("tenant");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?tenant=");

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task QueryStringResolver_WithCustomParamName_ReturnsTenantId()
	{
		var resolver = new QueryStringResolver("org");
		var context = new DefaultHttpContext();
		context.Request.QueryString = new QueryString("?org=globex");

		var result = await resolver.ResolveAsync(context);

		result.Should().Be("globex");
	}

	#endregion

	#region ClaimResolver

	[Fact]
	public async Task ClaimResolver_WithAuthenticatedAndClaim_ReturnsTenantId()
	{
		var claims = new[] { new Claim("tenant_id", "acme") };
		var identity = new ClaimsIdentity(claims, "TestAuth");
		var principal = new ClaimsPrincipal(identity);

		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext { User = principal };

		var result = await resolver.ResolveAsync(context);

		result.Should().Be("acme");
	}

	[Fact]
	public async Task ClaimResolver_WithAuthenticatedNoClaim_ReturnsNull()
	{
		var claims = new[] { new Claim("other", "value") };
		var identity = new ClaimsIdentity(claims, "TestAuth");
		var principal = new ClaimsPrincipal(identity);

		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext { User = principal };

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task ClaimResolver_WithUnauthenticatedUser_ReturnsNull()
	{
		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext();

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task ClaimResolver_WithEmptyClaimValue_ReturnsNull()
	{
		var claims = new[] { new Claim("tenant_id", "") };
		var identity = new ClaimsIdentity(claims, "TestAuth");
		var principal = new ClaimsPrincipal(identity);

		var resolver = new ClaimResolver("tenant_id");
		var context = new DefaultHttpContext { User = principal };

		var result = await resolver.ResolveAsync(context);

		result.Should().BeNull();
	}

	[Fact]
	public async Task ClaimResolver_WithCustomClaimType_ReturnsTenantId()
	{
		var claims = new[] { new Claim("org_id", "beta") };
		var identity = new ClaimsIdentity(claims, "TestAuth");
		var principal = new ClaimsPrincipal(identity);

		var resolver = new ClaimResolver("org_id");
		var context = new DefaultHttpContext { User = principal };

		var result = await resolver.ResolveAsync(context);

		result.Should().Be("beta");
	}

	#endregion

	#region CompositeTenantResolver

	[Fact]
	public async Task CompositeTenantResolver_FirstResolverMatches_ReturnsFirstResult()
	{
		var resolver1 = new HeaderResolver("X-Tenant-ID");
		var resolver2 = new SubdomainResolver();

		var composite = new CompositeTenantResolver(new ITenantResolver[] { resolver1, resolver2 });

		var context = new DefaultHttpContext();
		context.Request.Headers["X-Tenant-ID"] = "acme";
		context.Request.Host = new HostString("tenant.example.com");

		var result = await composite.ResolveAsync(context);

		result.Should().Be("acme");
	}

	[Fact]
	public async Task CompositeTenantResolver_FirstFallback_ReturnsSecondResult()
	{
		var resolver1 = new HeaderResolver("X-Tenant-ID");
		var resolver2 = new SubdomainResolver();

		var composite = new CompositeTenantResolver(new ITenantResolver[] { resolver1, resolver2 });

		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("tenant.example.com");

		var result = await composite.ResolveAsync(context);

		result.Should().Be("tenant");
	}

	[Fact]
	public async Task CompositeTenantResolver_AllNull_ReturnsNull()
	{
		var resolver1 = new HeaderResolver("X-Tenant-ID");
		var resolver2 = new SubdomainResolver();

		var composite = new CompositeTenantResolver(new ITenantResolver[] { resolver1, resolver2 });

		var context = new DefaultHttpContext();
		context.Request.Host = new HostString("example.com");

		var result = await composite.ResolveAsync(context);

		result.Should().BeNull();
	}

	#endregion
}

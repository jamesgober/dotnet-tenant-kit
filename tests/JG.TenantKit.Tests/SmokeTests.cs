namespace JG.TenantKit.Tests;

/// <summary>
/// Minimal smoke tests to verify core functionality compiles and runs.
/// Extended test suite can be added with proper test runner configuration.
/// </summary>
public class SmokeTests
{
	[Fact]
	public void HeaderResolver_InitializesWithoutError()
	{
		var resolver = new HeaderResolver("X-Tenant-ID");
		Assert.NotNull(resolver);
	}

	[Fact]
	public void SubdomainResolver_InitializesWithoutError()
	{
		var resolver = new SubdomainResolver();
		Assert.NotNull(resolver);
	}

	[Fact]
	public void RouteResolver_InitializesWithoutError()
	{
		var resolver = new RouteResolver();
		Assert.NotNull(resolver);
	}

	[Fact]
	public void QueryStringResolver_InitializesWithoutError()
	{
		var resolver = new QueryStringResolver("tenant");
		Assert.NotNull(resolver);
	}

	[Fact]
	public void ClaimResolver_InitializesWithoutError()
	{
		var resolver = new ClaimResolver("tenant_id");
		Assert.NotNull(resolver);
	}

	[Fact]
	public void InMemoryTenantStore_InitializesWithoutError()
	{
		var store = new InMemoryTenantStore(new Dictionary<string, TenantInfo>());
		Assert.NotNull(store);
	}

	[Fact]
	public void TenantContext_InitializesWithoutError()
	{
		var context = new TenantContext();
		Assert.NotNull(context);
		Assert.False(context.IsResolved);
	}

	[Fact]
	public void TenantKitOptions_InitializesWithDefault()
	{
		var options = new TenantKitOptions();
		Assert.NotNull(options);
	}
}

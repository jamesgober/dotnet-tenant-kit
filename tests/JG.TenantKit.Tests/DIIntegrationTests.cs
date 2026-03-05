namespace JG.TenantKit.Tests;

public class DIIntegrationTests
{
	[Fact]
	public void AddTenantKit_RegistersServices()
	{
		var services = new ServiceCollection();

		services.AddTenantKit()
			.AddTenantResolver<HeaderResolver>();

		var provider = services.BuildServiceProvider();
		var context = provider.GetRequiredService<ITenantContext>();
		var options = provider.GetRequiredService<TenantKitOptions>();

		context.Should().NotBeNull();
		options.Should().NotBeNull();
	}

	[Fact]
	public void AddTenantKit_WithMultipleResolvers_RegistersAll()
	{
		var services = new ServiceCollection();

		services.AddTenantKit()
			.AddTenantResolver<HeaderResolver>()
			.AddTenantResolver<SubdomainResolver>();

		var provider = services.BuildServiceProvider();
		var composite = provider.GetService<ITenantResolver>();

		composite.Should().NotBeNull();
	}

	[Fact]
	public void AddTenantKit_WithInMemoryStore_Succeeds()
	{
		var services = new ServiceCollection();
		var tenants = new Dictionary<string, TenantInfo> { ["acme"] = new("acme", "ACME", true) };

		services.AddTenantKit()
			.AddTenantResolver<HeaderResolver>()
			.AddInMemoryTenantStore(tenants);

		var provider = services.BuildServiceProvider();
		var store = provider.GetService<ITenantStore>();

		store.Should().NotBeNull();
		store.Should().BeOfType<InMemoryTenantStore>();
	}

	[Fact]
	public void AddTenantKit_WithConfigurationStore_Succeeds()
	{
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Tenants:acme:DisplayName"] = "ACME Corp",
				["Tenants:acme:IsEnabled"] = "true"
			})
			.Build();

		var services = new ServiceCollection();
		services.AddSingleton<IConfiguration>(config);

		services.AddTenantKit()
			.AddTenantResolver<HeaderResolver>()
			.AddConfigurationTenantStore();

		var provider = services.BuildServiceProvider();
		var store = provider.GetService<ITenantStore>();

		store.Should().NotBeNull();
	}

	[Fact]
	public void AddTenantKit_WithAllResolvers_Succeeds()
	{
		var services = new ServiceCollection();

		services.AddTenantKit()
			.AddTenantResolver<HeaderResolver>()
			.AddTenantResolver<SubdomainResolver>()
			.AddTenantResolver<RouteResolver>()
			.AddTenantResolver<QueryStringResolver>()
			.AddTenantResolver<ClaimResolver>()
			.AddInMemoryTenantStore(new Dictionary<string, TenantInfo>());

		var provider = services.BuildServiceProvider();
		var context = provider.GetRequiredService<ITenantContext>();

		context.Should().NotBeNull();
	}

	[Fact]
	public void AddTenantKit_WithDatabaseResolver_Succeeds()
	{
		var services = new ServiceCollection();
		var tenants = new Dictionary<string, TenantInfo> 
		{ 
			["acme"] = new("acme", "ACME", true, "Server=acme.db") 
		};

		services.AddTenantKit()
			.AddTenantResolver<HeaderResolver>()
			.AddInMemoryTenantStore(tenants);

		var provider = services.BuildServiceProvider();
		var resolver = provider.GetRequiredService<ITenantDatabaseResolver>();

		resolver.Should().NotBeNull();
	}
}

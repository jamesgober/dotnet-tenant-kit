namespace JG.TenantKit.Tests;

public class DIIntegrationTests
{
	[Fact]
	public void AddTenantKit_WithHeaderResolver_RegistersServices()
	{
		// Arrange
		var services = new ServiceCollection();

		// Act
		services
			.AddTenantKit(options => options.FallbackTenantId = "default")
			.AddHeaderTenantResolver();

		var sp = services.BuildServiceProvider();

		// Assert
		var tenantContext = sp.GetRequiredService<ITenantContext>();
		tenantContext.Should().NotBeNull();
		tenantContext.Should().BeOfType<TenantContext>();

		var options = sp.GetRequiredService<TenantKitOptions>();
		options.FallbackTenantId.Should().Be("default");
	}

	[Fact]
	public void AddTenantKit_WithMultipleResolvers_RegistersAllResolvers()
	{
		// Arrange
		var services = new ServiceCollection();

		// Act
		services
			.AddTenantKit()
			.AddHeaderTenantResolver()
			.AddRouteTenantResolver();

		var sp = services.BuildServiceProvider();

		// Assert
		var resolver = sp.GetRequiredService<ITenantResolver>();
		resolver.Should().NotBeNull();
	}

	[Fact]
	public void AddInMemoryTenantStore_RegistersStore()
	{
		// Arrange
		var services = new ServiceCollection();
		var tenants = new Dictionary<string, TenantInfo>
		{
			["acme"] = new("acme", "ACME", true)
		};

		// Act
		services
			.AddTenantKit()
			.AddHeaderTenantResolver()
			.AddInMemoryTenantStore(tenants);

		var sp = services.BuildServiceProvider();

		// Assert
		var store = sp.GetRequiredService<ITenantStore>();
		store.Should().NotBeNull();
	}

	[Fact]
	public void AddConfigurationTenantStore_RegistersStore()
	{
		// Arrange
		var services = new ServiceCollection();
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Tenants:acme:DisplayName"] = "ACME"
			})
			.Build();

		// Act
		services
			.AddTenantKit()
			.AddHeaderTenantResolver()
			.AddConfigurationTenantStore();

		services.AddSingleton<IConfiguration>(config);

		var sp = services.BuildServiceProvider();

		// Assert
		var store = sp.GetRequiredService<ITenantStore>();
		store.Should().NotBeNull();
		store.Should().BeOfType<ConfigurationTenantStore>();
	}

	[Fact]
	public void AddTenantKit_WithoutResolvers_ThrowsWhenResolvingTenantResolver()
	{
		// Arrange
		var services = new ServiceCollection();

		// Act
		services.AddTenantKit();
		var sp = services.BuildServiceProvider();

		// Assert
		var ex = Assert.Throws<InvalidOperationException>(() => sp.GetRequiredService<ITenantResolver>());
		ex.Message.Should().Contain("No tenant resolvers");
	}

	[Fact]
	public void AddTenantResolver_WithFactory_RegistersResolver()
	{
		// Arrange
		var services = new ServiceCollection();

		// Act
		services
			.AddTenantKit()
			.AddTenantResolver(sp => new HeaderResolver("X-Org-ID"));

		var sp = services.BuildServiceProvider();

		// Assert
		var resolver = sp.GetRequiredService<ITenantResolver>();
		resolver.Should().NotBeNull();
	}

	[Fact]
	public void AddTenantStore_WithFactory_RegistersStore()
	{
		// Arrange
		var services = new ServiceCollection();

		// Act
		services
			.AddTenantKit()
			.AddHeaderTenantResolver()
			.AddTenantStore(sp => new InMemoryTenantStore(new Dictionary<string, TenantInfo>()));

		var sp = services.BuildServiceProvider();

		// Assert
		var store = sp.GetRequiredService<ITenantStore>();
		store.Should().NotBeNull();
	}

	[Fact]
	public void AllBuiltInResolvers_CanBeRegistered()
	{
		// Arrange
		var services = new ServiceCollection();

		// Act
		services
			.AddTenantKit()
			.AddSubdomainTenantResolver()
			.AddHeaderTenantResolver("X-Tenant")
			.AddRouteTenantResolver()
			.AddQueryStringTenantResolver("org")
			.AddClaimTenantResolver("org_id");

		var sp = services.BuildServiceProvider();

		// Assert
		var resolver = sp.GetRequiredService<ITenantResolver>();
		resolver.Should().NotBeNull();
	}
}

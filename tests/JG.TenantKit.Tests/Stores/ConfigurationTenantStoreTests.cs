namespace JG.TenantKit.Tests;

public class ConfigurationTenantStoreTests
{
	[Fact]
	public async Task GetByIdAsync_WithExistingTenant_ReturnsTenantInfo()
	{
		// Arrange
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Tenants:acme:DisplayName"] = "ACME Corp",
				["Tenants:acme:IsEnabled"] = "true",
				["Tenants:acme:ConnectionString"] = "Server=localhost;Database=acme"
			})
			.Build();

		var store = new ConfigurationTenantStore(config);

		// Act
		var result = await store.GetByIdAsync("acme");

		// Assert
		result.Should().NotBeNull();
		result!.TenantId.Should().Be("acme");
		result.DisplayName.Should().Be("ACME Corp");
		result.IsEnabled.Should().BeTrue();
		result.ConnectionString.Should().Be("Server=localhost;Database=acme");
	}

	[Fact]
	public async Task GetByIdAsync_WithNonExistentTenant_ReturnsNull()
	{
		// Arrange
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>())
			.Build();

		var store = new ConfigurationTenantStore(config);

		// Act
		var result = await store.GetByIdAsync("nonexistent");

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task GetByIdAsync_WithDisabledTenant_ReturnsDisabledTenant()
	{
		// Arrange
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Tenants:acme:DisplayName"] = "ACME Corp",
				["Tenants:acme:IsEnabled"] = "false"
			})
			.Build();

		var store = new ConfigurationTenantStore(config);

		// Act
		var result = await store.GetByIdAsync("acme");

		// Assert
		result.Should().NotBeNull();
		result!.IsEnabled.Should().BeFalse();
	}

	[Fact]
	public async Task GetByIdAsync_WithMissingDisplayName_UsesDefaultDisplayName()
	{
		// Arrange
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Tenants:acme:IsEnabled"] = "true"
			})
			.Build();

		var store = new ConfigurationTenantStore(config);

		// Act
		var result = await store.GetByIdAsync("acme");

		// Assert
		result.Should().NotBeNull();
		result!.DisplayName.Should().Be("acme");
	}

	[Fact]
	public async Task GetByIdAsync_WithProperties_ReturnsProperties()
	{
		// Arrange
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Tenants:acme:DisplayName"] = "ACME Corp",
				["Tenants:acme:IsEnabled"] = "true",
				["Tenants:acme:Properties:Feature1"] = "enabled",
				["Tenants:acme:Properties:Feature2"] = "disabled"
			})
			.Build();

		var store = new ConfigurationTenantStore(config);

		// Act
		var result = await store.GetByIdAsync("acme");

		// Assert
		result.Should().NotBeNull();
		result!.Properties.Should().NotBeNull();
		result.Properties!.Count.Should().Be(2);
		result.Properties["Feature1"].Should().Be("enabled");
		result.Properties["Feature2"].Should().Be("disabled");
	}

	[Fact]
	public void Constructor_WithNullConfiguration_ThrowsArgumentNullException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => new ConfigurationTenantStore(null!));
		ex.ParamName.Should().Be("configuration");
	}

	[Fact]
	public void GetByIdAsync_WithNullTenantId_ThrowsArgumentException()
	{
		// Arrange
		var config = new ConfigurationBuilder().Build();
		var store = new ConfigurationTenantStore(config);

		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => store.GetByIdAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("tenantId");
	}

	[Fact]
	public async Task GetByIdAsync_WithMissingIsEnabledSection_DefaultsToTrue()
	{
		// Arrange - IsEnabled not specified at all
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Tenants:acme:DisplayName"] = "ACME Corp"
				// IsEnabled key is missing
			})
			.Build();

		var store = new ConfigurationTenantStore(config);

		// Act
		var result = await store.GetByIdAsync("acme");

		// Assert - Should default to true when missing
		result.Should().NotBeNull();
		result!.IsEnabled.Should().BeTrue();
	}

	[Fact]
	public async Task GetByIdAsync_WithUnparseableIsEnabledValue_DefaultsToTrue()
	{
		// Arrange - IsEnabled set to unparseable value
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Tenants:acme:DisplayName"] = "ACME Corp",
				["Tenants:acme:IsEnabled"] = "maybe"  // Not a valid boolean
			})
			.Build();

		var store = new ConfigurationTenantStore(config);

		// Act
		var result = await store.GetByIdAsync("acme");

		// Assert - Should default to true when unparseable
		result.Should().NotBeNull();
		result!.IsEnabled.Should().BeTrue();
	}
}

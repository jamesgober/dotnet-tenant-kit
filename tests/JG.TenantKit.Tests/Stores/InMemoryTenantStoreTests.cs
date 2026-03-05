namespace JG.TenantKit.Tests;

public class InMemoryTenantStoreTests
{
	[Fact]
	public async Task GetByIdAsync_WithExistingTenant_ReturnsTenantInfo()
	{
		// Arrange
		var tenants = new Dictionary<string, TenantInfo>
		{
			["acme"] = new("acme", "ACME Corp", true, "Server=localhost;Database=acme")
		};
		var store = new InMemoryTenantStore(tenants);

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
		var tenants = new Dictionary<string, TenantInfo>();
		var store = new InMemoryTenantStore(tenants);

		// Act
		var result = await store.GetByIdAsync("nonexistent");

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public void GetByIdAsync_WithNullTenantId_ThrowsArgumentException()
	{
		// Arrange
		var tenants = new Dictionary<string, TenantInfo>();
		var store = new InMemoryTenantStore(tenants);

		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => store.GetByIdAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("tenantId");
	}

	[Fact]
	public void GetByIdAsync_WithWhitespaceTenantId_ThrowsArgumentException()
	{
		// Arrange
		var tenants = new Dictionary<string, TenantInfo>();
		var store = new InMemoryTenantStore(tenants);

		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => store.GetByIdAsync("  ").GetAwaiter().GetResult());
		ex.ParamName.Should().Be("tenantId");
	}

	[Fact]
	public void Constructor_WithNullTenants_ThrowsArgumentNullException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => new InMemoryTenantStore(null!));
		ex.ParamName.Should().Be("tenants");
	}

	[Fact]
	public async Task GetByIdAsync_WithMultipleTenants_ReturnsCorrectTenant()
	{
		// Arrange
		var tenants = new Dictionary<string, TenantInfo>
		{
			["acme"] = new("acme", "ACME", true),
			["globex"] = new("globex", "Globex", true)
		};
		var store = new InMemoryTenantStore(tenants);

		// Act
		var acme = await store.GetByIdAsync("acme");
		var globex = await store.GetByIdAsync("globex");

		// Assert
		acme!.TenantId.Should().Be("acme");
		globex!.TenantId.Should().Be("globex");
	}

	[Fact]
	public async Task GetByIdAsync_WithDifferentCaseTenantId_ReturnsCorrectTenant()
	{
		// Arrange - Store initialized with lowercase
		var tenants = new Dictionary<string, TenantInfo>
		{
			["acme"] = new("acme", "ACME Corp", true)
		};
		var store = new InMemoryTenantStore(tenants);

		// Act - Lookup with different cases
		var resultLower = await store.GetByIdAsync("acme");
		var resultUpper = await store.GetByIdAsync("ACME");
		var resultMixed = await store.GetByIdAsync("AcMe");

		// Assert - All should find the same tenant
		resultLower.Should().NotBeNull();
		resultUpper.Should().NotBeNull();
		resultMixed.Should().NotBeNull();
		resultLower!.TenantId.Should().Be("acme");
		resultUpper!.TenantId.Should().Be("acme");
		resultMixed!.TenantId.Should().Be("acme");
	}
}

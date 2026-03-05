namespace JG.TenantKit.Tests;

public class TenantDatabaseResolverTests
{
	[Fact]
	public async Task GetConnectionStringAsync_WithValidTenant_ReturnsConnectionString()
	{
		// Arrange
		var tenantInfo = new TenantInfo("acme", "ACME Corp", true, "Server=acme.db;Database=acme");
		var store = new InMemoryTenantStore(new Dictionary<string, TenantInfo> { ["acme"] = tenantInfo });
		var resolver = new TenantDatabaseResolver(store);

		// Act
		var connectionString = await resolver.GetConnectionStringAsync("acme");

		// Assert
		connectionString.Should().Be("Server=acme.db;Database=acme");
	}

	[Fact]
	public async Task GetConnectionStringAsync_WithNoConnectionString_ReturnsNull()
	{
		// Arrange
		var tenantInfo = new TenantInfo("acme", "ACME Corp", true);
		var store = new InMemoryTenantStore(new Dictionary<string, TenantInfo> { ["acme"] = tenantInfo });
		var resolver = new TenantDatabaseResolver(store);

		// Act
		var connectionString = await resolver.GetConnectionStringAsync("acme");

		// Assert
		connectionString.Should().BeNull();
	}

	[Fact]
	public async Task GetConnectionStringAsync_WithMissingTenant_ReturnsNull()
	{
		// Arrange
		var store = new InMemoryTenantStore(new Dictionary<string, TenantInfo>());
		var resolver = new TenantDatabaseResolver(store);

		// Act
		var connectionString = await resolver.GetConnectionStringAsync("nonexistent");

		// Assert
		connectionString.Should().BeNull();
	}

	[Fact]
	public void GetConnectionStringAsync_WithNullTenantId_ThrowsArgumentException()
	{
		// Arrange
		var store = new InMemoryTenantStore(new Dictionary<string, TenantInfo>());
		var resolver = new TenantDatabaseResolver(store);

		// Act & Assert
		var act = () => resolver.GetConnectionStringAsync(null!).GetAwaiter().GetResult();
		act.Should().Throw<ArgumentException>();
	}

	[Fact]
	public void Constructor_WithNullStore_ThrowsArgumentNullException()
	{
		// Act & Assert
		var act = () => new TenantDatabaseResolver(null!);
		act.Should().Throw<ArgumentNullException>();
	}
}

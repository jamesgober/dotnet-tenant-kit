namespace JG.TenantKit.Tests;

public class TenantDatabaseResolverTests
{
	[Fact]
	public async Task GetConnectionStringAsync_WithExistingTenant_ReturnsConnectionString()
	{
		// Arrange
		var store = Substitute.For<ITenantStore>();
		var connectionString = "Server=localhost;Database=acme";
		var tenantInfo = new TenantInfo("acme", "ACME", true, connectionString);
		store.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenantInfo));

		var resolver = new TenantDatabaseResolver(store);

		// Act
		var result = await resolver.GetConnectionStringAsync("acme");

		// Assert
		result.Should().Be(connectionString);
		await store.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetConnectionStringAsync_WithTenantWithoutConnectionString_ReturnsNull()
	{
		// Arrange
		var store = Substitute.For<ITenantStore>();
		var tenantInfo = new TenantInfo("acme", "ACME", true);
		store.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenantInfo));

		var resolver = new TenantDatabaseResolver(store);

		// Act
		var result = await resolver.GetConnectionStringAsync("acme");

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public async Task GetConnectionStringAsync_WithNonExistentTenant_ReturnsNull()
	{
		// Arrange
		var store = Substitute.For<ITenantStore>();
		store.GetByIdAsync("nonexistent", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(result: null));

		var resolver = new TenantDatabaseResolver(store);

		// Act
		var result = await resolver.GetConnectionStringAsync("nonexistent");

		// Assert
		result.Should().BeNull();
	}

	[Fact]
	public void GetConnectionStringAsync_WithNullTenantId_ThrowsArgumentException()
	{
		// Arrange
		var store = Substitute.For<ITenantStore>();
		var resolver = new TenantDatabaseResolver(store);

		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => resolver.GetConnectionStringAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("tenantId");
	}

	[Fact]
	public void Constructor_WithNullStore_ThrowsArgumentNullException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => new TenantDatabaseResolver(null!));
		ex.ParamName.Should().Be("tenantStore");
	}
}

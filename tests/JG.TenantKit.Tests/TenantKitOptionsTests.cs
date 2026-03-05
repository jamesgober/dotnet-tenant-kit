namespace JG.TenantKit.Tests;

public class TenantKitOptionsTests
{
	[Fact]
	public void Validate_WithValidOptions_DoesNotThrow()
	{
		// Arrange
		var options = new TenantKitOptions();

		// Act & Assert
		options.Validate();
	}

	[Fact]
	public void Validate_WithNegativeCacheTtl_ThrowsInvalidOperationException()
	{
		// Arrange
		var options = new TenantKitOptions { CacheTtl = TimeSpan.FromSeconds(-1) };

		// Act & Assert
		var ex = Assert.Throws<InvalidOperationException>(() => options.Validate());
		ex.Message.Should().Contain("CacheTtl");
	}

	[Fact]
	public void Validate_WithNullTenantHeaderName_ThrowsInvalidOperationException()
	{
		// Arrange
		var options = new TenantKitOptions { TenantHeaderName = null! };

		// Act & Assert
		var ex = Assert.Throws<InvalidOperationException>(() => options.Validate());
		ex.Message.Should().Contain("TenantHeaderName");
	}

	[Fact]
	public void Validate_WithWhitespaceTenantClaimType_ThrowsInvalidOperationException()
	{
		// Arrange
		var options = new TenantKitOptions { TenantClaimType = "  " };

		// Act & Assert
		var ex = Assert.Throws<InvalidOperationException>(() => options.Validate());
		ex.Message.Should().Contain("TenantClaimType");
	}

	[Fact]
	public void DefaultOptions_HasExpectedValues()
	{
		// Arrange & Act
		var options = new TenantKitOptions();

		// Assert
		options.FallbackTenantId.Should().BeNull();
		options.CacheTtl.Should().Be(TimeSpan.FromMinutes(5));
		options.RequireResolution.Should().BeTrue();
		options.TenantHeaderName.Should().Be("X-Tenant-ID");
		options.TenantClaimType.Should().Be("tenant_id");
	}
}

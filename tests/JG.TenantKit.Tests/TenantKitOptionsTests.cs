namespace JG.TenantKit.Tests;

public class TenantKitOptionsTests
{
	[Fact]
	public void Options_HasValidDefaults()
	{
		var options = new TenantKitOptions();

		options.FallbackTenantId.Should().BeNull();
		options.RequireResolution.Should().BeFalse();
		options.CacheTtl.Should().Be(TimeSpan.FromMinutes(5));
	}

	[Fact]
	public void Options_CanSetFallbackTenant()
	{
		var options = new TenantKitOptions { FallbackTenantId = "default" };

		options.FallbackTenantId.Should().Be("default");
	}

	[Fact]
	public void Options_CanSetRequireResolution()
	{
		var options = new TenantKitOptions { RequireResolution = true };

		options.RequireResolution.Should().BeTrue();
	}

	[Fact]
	public void Options_CanSetCacheTtl()
	{
		var ttl = TimeSpan.FromMinutes(10);
		var options = new TenantKitOptions { CacheTtl = ttl };

		options.CacheTtl.Should().Be(ttl);
	}

	[Fact]
	public void Options_WithNegativeTTL_Throws()
	{
		var act = () => new TenantKitOptions { CacheTtl = TimeSpan.FromSeconds(-1) };

		act.Should().Throw<ArgumentException>();
	}

	[Fact]
	public void Options_WithZeroTTL_Throws()
	{
		var act = () => new TenantKitOptions { CacheTtl = TimeSpan.Zero };

		act.Should().Throw<ArgumentException>();
	}
}

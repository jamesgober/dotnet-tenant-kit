namespace JG.TenantKit.Tests;

public class TenantKitOptionsTests
{
	[Fact]
	public void Options_HasValidDefaults()
	{
		var options = new TenantKitOptions();

		options.FallbackTenantId.Should().BeNull();
		options.RequireResolution.Should().BeTrue();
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
		var options = new TenantKitOptions { RequireResolution = false };

		options.RequireResolution.Should().BeFalse();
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
		var options = new TenantKitOptions { CacheTtl = TimeSpan.FromSeconds(-1) };

		var act = () => options.Validate();

		act.Should().Throw<InvalidOperationException>();
	}
}

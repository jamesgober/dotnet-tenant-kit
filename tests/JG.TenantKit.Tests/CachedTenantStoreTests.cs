namespace JG.TenantKit.Tests;

public class CachedTenantStoreTests
{
	[Fact]
	public async Task GetByIdAsync_FirstLookup_CallsInnerStore()
	{
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		var result = await cachedStore.GetByIdAsync("acme");

		result.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_SecondLookupBeforeTTL_SkipsInnerStore()
	{
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		var result1 = await cachedStore.GetByIdAsync("acme");
		timeProvider.Advance(TimeSpan.FromSeconds(5));
		var result2 = await cachedStore.GetByIdAsync("acme");

		result1.Should().Be(tenant);
		result2.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_LookupAfterTTLExpires_CallsInnerStoreAgain()
	{
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		var result1 = await cachedStore.GetByIdAsync("acme");
		timeProvider.Advance(TimeSpan.FromSeconds(11));
		var result2 = await cachedStore.GetByIdAsync("acme");

		result1.Should().Be(tenant);
		result2.Should().Be(tenant);
		await innerStore.Received(2).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_CacheIsCaseInsensitive()
	{
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		var result1 = await cachedStore.GetByIdAsync("acme");
		var result2 = await cachedStore.GetByIdAsync("ACME");
		var result3 = await cachedStore.GetByIdAsync("AcMe");

		result1.Should().Be(tenant);
		result2.Should().Be(tenant);
		result3.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_CachesNullResults()
	{
		var innerStore = Substitute.For<ITenantStore>();
		innerStore.GetByIdAsync("nonexistent", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(result: null));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		var result1 = await cachedStore.GetByIdAsync("nonexistent");
		var result2 = await cachedStore.GetByIdAsync("nonexistent");

		result1.Should().BeNull();
		result2.Should().BeNull();
		await innerStore.Received(1).GetByIdAsync("nonexistent", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_DifferentTenantIds_CachedIndependently()
	{
		var innerStore = Substitute.For<ITenantStore>();
		var acmeTenant = new TenantInfo("acme", "ACME Corp", true);
		var betaTenant = new TenantInfo("beta", "Beta Org", true);

		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(acmeTenant));
		innerStore.GetByIdAsync("beta", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(betaTenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		var acmeResult1 = await cachedStore.GetByIdAsync("acme");
		var betaResult1 = await cachedStore.GetByIdAsync("beta");
		var acmeResult2 = await cachedStore.GetByIdAsync("acme");
		var betaResult2 = await cachedStore.GetByIdAsync("beta");

		acmeResult1.Should().Be(acmeTenant);
		betaResult1.Should().Be(betaTenant);
		acmeResult2.Should().Be(acmeTenant);
		betaResult2.Should().Be(betaTenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());
		await innerStore.Received(1).GetByIdAsync("beta", Arg.Any<CancellationToken>());
	}

	[Fact]
	public void GetByIdAsync_WithNullTenantId_ThrowsArgumentException()
	{
		var innerStore = Substitute.For<ITenantStore>();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10));

		var ex = Assert.Throws<ArgumentException>(() => cachedStore.GetByIdAsync(null!).GetAwaiter().GetResult());

		ex.ParamName.Should().Be("tenantId");
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public void GetByIdAsync_WithWhitespaceTenantId_ThrowsArgumentException(string tenantId)
	{
		var innerStore = Substitute.For<ITenantStore>();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10));

		var ex = Assert.Throws<ArgumentException>(() => cachedStore.GetByIdAsync(tenantId).GetAwaiter().GetResult());

		ex.ParamName.Should().Be("tenantId");
	}

	#region Helper: AdvancingTimeProvider

	private sealed class AdvancingTimeProvider : TimeProvider
	{
		private DateTimeOffset _currentTime;

		public AdvancingTimeProvider()
		{
			_currentTime = DateTimeOffset.UtcNow;
		}

		public void Advance(TimeSpan duration)
		{
			_currentTime = _currentTime.Add(duration);
		}

		public override DateTimeOffset GetUtcNow()
		{
			return _currentTime;
		}

		public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
		{
			throw new NotImplementedException();
		}
	}

	#endregion
}

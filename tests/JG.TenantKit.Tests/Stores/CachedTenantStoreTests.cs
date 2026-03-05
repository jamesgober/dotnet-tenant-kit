namespace JG.TenantKit.Tests;

public class CachedTenantStoreTests
{
	[Fact]
	public async Task GetByIdAsync_WithCacheMiss_FetchesFromInnerStore()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromMinutes(5));

		// Act
		var result = await cachedStore.GetByIdAsync("acme");

		// Assert
		result.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_WithCacheHit_ReturnsCachedValue()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromMinutes(5));

		// Act
		_ = await cachedStore.GetByIdAsync("acme");
		var result = await cachedStore.GetByIdAsync("acme");

		// Assert
		result.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_WithExpiredCache_RefetchesFromInnerStore()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var fakeTimeProvider = new FakeTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(5), fakeTimeProvider);

		// Act
		_ = await cachedStore.GetByIdAsync("acme");  // First call - cache miss
		fakeTimeProvider.Advance(TimeSpan.FromSeconds(6));  // Advance past TTL
		var result = await cachedStore.GetByIdAsync("acme");  // Second call - cache expired

		// Assert
		result.Should().Be(tenant);
		await innerStore.Received(2).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_WithTimeProviderAdvance_CacheStillValid()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var fakeTimeProvider = new FakeTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), fakeTimeProvider);

		// Act
		_ = await cachedStore.GetByIdAsync("acme");  // First call - cache miss
		fakeTimeProvider.Advance(TimeSpan.FromSeconds(5));  // Advance but not past TTL
		var result = await cachedStore.GetByIdAsync("acme");  // Second call - cache still valid

		// Assert
		result.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());  // Only called once
	}

	[Fact]
	public void Constructor_WithNullInnerStore_ThrowsArgumentNullException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => new CachedTenantStore(null!, TimeSpan.FromMinutes(5)));
		ex.ParamName.Should().Be("innerStore");
	}

	[Fact]
	public void GetByIdAsync_WithNullTenantId_ThrowsArgumentException()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromMinutes(5));

		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => cachedStore.GetByIdAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("tenantId");
	}

	/// <summary>
	/// Fake TimeProvider for testing cache expiration with deterministic time advancement.
	/// </summary>
	private sealed class FakeTimeProvider : TimeProvider
	{
		private DateTimeOffset _currentTime = DateTimeOffset.UtcNow;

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
			throw new NotImplementedException("FakeTimeProvider does not support timers");
		}
	}
}

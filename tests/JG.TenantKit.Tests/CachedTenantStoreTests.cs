namespace JG.TenantKit.Tests;

/// <summary>
/// Comprehensive tests for CachedTenantStore with TimeProvider-based cache expiration.
/// </summary>
public class CachedTenantStoreTests
{
	#region Cache Miss / Hit Scenarios

	[Fact]
	public async Task GetByIdAsync_FirstLookup_IsAMissCalling InnerStore()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		// Act
		var result = await cachedStore.GetByIdAsync("acme");

		// Assert
		result.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_SecondLookupBeforeTTL_IsCacheHitSkippingInnerStore()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		// Act
		var result1 = await cachedStore.GetByIdAsync("acme");  // Cache miss
		timeProvider.Advance(TimeSpan.FromSeconds(5));          // Advance 5 seconds (within 10-second TTL)
		var result2 = await cachedStore.GetByIdAsync("acme");   // Cache hit

		// Assert
		result1.Should().Be(tenant);
		result2.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());  // Only called once
	}

	[Fact]
	public async Task GetByIdAsync_LookupAfterTTLExpires_IsMissCallsInnerStoreAgain()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cacheTtl = TimeSpan.FromSeconds(10);
		var cachedStore = new CachedTenantStore(innerStore, cacheTtl, timeProvider);

		// Act
		var result1 = await cachedStore.GetByIdAsync("acme");       // Cache miss
		timeProvider.Advance(TimeSpan.FromSeconds(11));             // Advance past TTL
		var result2 = await cachedStore.GetByIdAsync("acme");       // Cache expired, calls inner store again

		// Assert
		result1.Should().Be(tenant);
		result2.Should().Be(tenant);
		await innerStore.Received(2).GetByIdAsync("acme", Arg.Any<CancellationToken>());  // Called twice
	}

	#endregion

	#region Case Insensitivity

	[Fact]
	public async Task GetByIdAsync_CacheIsCaseInsensitive_DifferentCasesReturnCachedResult()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		// Act
		var result1 = await cachedStore.GetByIdAsync("acme");   // Cache with lowercase
		var result2 = await cachedStore.GetByIdAsync("ACME");   // Lookup with uppercase
		var result3 = await cachedStore.GetByIdAsync("AcMe");   // Lookup with mixed case

		// Assert
		result1.Should().Be(tenant);
		result2.Should().Be(tenant);
		result3.Should().Be(tenant);
		await innerStore.Received(1).GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());  // Only called once
	}

	#endregion

	#region Null Result Caching

	[Fact]
	public async Task GetByIdAsync_CachesNullResults_SubsequentLookupsReturnNullWithoutHittingStore()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		innerStore.GetByIdAsync("nonexistent", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(result: null));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		// Act
		var result1 = await cachedStore.GetByIdAsync("nonexistent");  // Cache miss, inner store returns null
		var result2 = await cachedStore.GetByIdAsync("nonexistent");  // Cache hit with null value

		// Assert
		result1.Should().BeNull();
		result2.Should().BeNull();
		await innerStore.Received(1).GetByIdAsync("nonexistent", Arg.Any<CancellationToken>());  // Only called once
	}

	[Fact]
	public async Task GetByIdAsync_NullCacheAlsoExpires_RefreshesAfterTTL()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);

		// First call returns null, second call returns tenant
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>())
			.Returns(new ValueTask<TenantInfo?>(result: null))
			.AndThen(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(5), timeProvider);

		// Act
		var result1 = await cachedStore.GetByIdAsync("acme");       // Cache miss, returns null
		timeProvider.Advance(TimeSpan.FromSeconds(6));              // Advance past TTL
		var result2 = await cachedStore.GetByIdAsync("acme");       // Cache expired, hits store again

		// Assert
		result1.Should().BeNull();
		result2.Should().Be(tenant);
		await innerStore.Received(2).GetByIdAsync("acme", Arg.Any<CancellationToken>());
	}

	#endregion

	#region Independent Caching

	[Fact]
	public async Task GetByIdAsync_DifferentTenantIds_CachedIndependently()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var acmeTenant = new TenantInfo("acme", "ACME Corp", true);
		var betaTenant = new TenantInfo("beta", "Beta Org", true);

		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(acmeTenant));
		innerStore.GetByIdAsync("beta", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(betaTenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		// Act
		var acmeResult1 = await cachedStore.GetByIdAsync("acme");     // Cache miss
		var betaResult1 = await cachedStore.GetByIdAsync("beta");     // Cache miss
		var acmeResult2 = await cachedStore.GetByIdAsync("acme");     // Cache hit
		var betaResult2 = await cachedStore.GetByIdAsync("beta");     // Cache hit

		// Assert
		acmeResult1.Should().Be(acmeTenant);
		betaResult1.Should().Be(betaTenant);
		acmeResult2.Should().Be(acmeTenant);
		betaResult2.Should().Be(betaTenant);
		await innerStore.Received(1).GetByIdAsync("acme", Arg.Any<CancellationToken>());
		await innerStore.Received(1).GetByIdAsync("beta", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetByIdAsync_DifferentTenantIds_ExpireIndependently()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var acmeTenant = new TenantInfo("acme", "ACME Corp", true);
		var betaTenant = new TenantInfo("beta", "Beta Org", true);

		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(acmeTenant));
		innerStore.GetByIdAsync("beta", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(betaTenant));

		var timeProvider = new AdvancingTimeProvider();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10), timeProvider);

		// Act
		var acmeResult1 = await cachedStore.GetByIdAsync("acme");     // Cache miss
		var betaResult1 = await cachedStore.GetByIdAsync("beta");     // Cache miss
		timeProvider.Advance(TimeSpan.FromSeconds(11));               // Advance past TTL
		var acmeResult2 = await cachedStore.GetByIdAsync("acme");     // Cache expired
		var betaResult2 = await cachedStore.GetByIdAsync("beta");     // Cache expired

		// Assert
		acmeResult1.Should().Be(acmeTenant);
		betaResult1.Should().Be(betaTenant);
		acmeResult2.Should().Be(acmeTenant);
		betaResult2.Should().Be(betaTenant);
		await innerStore.Received(2).GetByIdAsync("acme", Arg.Any<CancellationToken>());
		await innerStore.Received(2).GetByIdAsync("beta", Arg.Any<CancellationToken>());
	}

	#endregion

	#region Validation

	[Fact]
	public void GetByIdAsync_WithNullTenantId_ThrowsArgumentException()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10));

		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => cachedStore.GetByIdAsync(null!).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("tenantId");
		ex.Message.Should().Contain("null or whitespace");
	}

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	[InlineData("\t")]
	public void GetByIdAsync_WithWhitespaceTenantId_ThrowsArgumentException(string tenantId)
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(10));

		// Act & Assert
		var ex = Assert.Throws<ArgumentException>(() => cachedStore.GetByIdAsync(tenantId).GetAwaiter().GetResult());
		ex.ParamName.Should().Be("tenantId");
	}

	[Fact]
	public void Constructor_WithNullInnerStore_ThrowsArgumentNullException()
	{
		// Act & Assert
		var ex = Assert.Throws<ArgumentNullException>(() => new CachedTenantStore(null!, TimeSpan.FromSeconds(10)));
		ex.ParamName.Should().Be("innerStore");
	}

	#endregion

	#region TimeProvider Usage

	[Fact]
	public async Task GetByIdAsync_UsesTimeProvider_ForDeterministicCacheBehavior()
	{
		// Arrange
		var innerStore = Substitute.For<ITenantStore>();
		var tenant = new TenantInfo("acme", "ACME Corp", true);
		innerStore.GetByIdAsync("acme", Arg.Any<CancellationToken>()).Returns(new ValueTask<TenantInfo?>(tenant));

		var timeProvider = new AdvancingTimeProvider(new DateTime(2026, 3, 4, 12, 0, 0, DateTimeKind.Utc));
		var cachedStore = new CachedTenantStore(innerStore, TimeSpan.FromSeconds(60), timeProvider);

		// Act
		var result1 = await cachedStore.GetByIdAsync("acme");       // Cache at 12:00:00
		timeProvider.SetCurrentTime(new DateTime(2026, 3, 4, 12, 0, 30, DateTimeKind.Utc));  // Set to 12:00:30
		var result2 = await cachedStore.GetByIdAsync("acme");       // Still cached (30 sec < 60 sec TTL)
		timeProvider.SetCurrentTime(new DateTime(2026, 3, 4, 12, 1, 5, DateTimeKind.Utc));   // Set to 12:01:05
		var result3 = await cachedStore.GetByIdAsync("acme");       // Expired (65 sec > 60 sec TTL)

		// Assert
		result1.Should().Be(tenant);
		result2.Should().Be(tenant);
		result3.Should().Be(tenant);
		await innerStore.Received(2).GetByIdAsync("acme", Arg.Any<CancellationToken>());  // Called at 12:00:00 and 12:01:05
	}

	#endregion

	#region Helper Class: AdvancingTimeProvider

	/// <summary>
	/// Fake TimeProvider for testing cache expiration with deterministic time advancement.
	/// Allows setting current time or advancing it by a duration.
	/// </summary>
	private sealed class AdvancingTimeProvider : TimeProvider
	{
		private DateTimeOffset _currentTime;

		public AdvancingTimeProvider()
		{
			_currentTime = DateTimeOffset.UtcNow;
		}

		public AdvancingTimeProvider(DateTime utcTime)
		{
			_currentTime = new DateTimeOffset(utcTime, TimeSpan.Zero);
		}

		public void Advance(TimeSpan duration)
		{
			_currentTime = _currentTime.Add(duration);
		}

		public void SetCurrentTime(DateTime utcTime)
		{
			_currentTime = new DateTimeOffset(utcTime, TimeSpan.Zero);
		}

		public override DateTimeOffset GetUtcNow()
		{
			return _currentTime;
		}

		public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
		{
			throw new NotImplementedException("AdvancingTimeProvider does not support timers");
		}
	}

	#endregion
}

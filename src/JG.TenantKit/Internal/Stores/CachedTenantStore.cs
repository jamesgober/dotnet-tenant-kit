namespace JG.TenantKit.Internal.Stores;

/// <summary>
/// Wraps a tenant store with caching to reduce repeated lookups.
/// </summary>
internal sealed class CachedTenantStore : ITenantStore
{
	private readonly ITenantStore _innerStore;
	private readonly TimeSpan _cacheTtl;
	private readonly TimeProvider _timeProvider;
	private readonly ConcurrentDictionary<string, CacheEntry> _cache;

	private sealed class CacheEntry
	{
		public TenantInfo? Value { get; init; }
		public DateTimeOffset ExpiresAt { get; init; }

		public bool IsExpired(DateTimeOffset utcNow) => utcNow >= ExpiresAt;
	}

	public CachedTenantStore(ITenantStore innerStore, TimeSpan cacheTtl, TimeProvider? timeProvider = null)
	{
		_innerStore = innerStore ?? throw new ArgumentNullException(nameof(innerStore));
		_cacheTtl = cacheTtl;
		_timeProvider = timeProvider ?? TimeProvider.System;
		_cache = new ConcurrentDictionary<string, CacheEntry>(StringComparer.OrdinalIgnoreCase);
	}

	public async ValueTask<TenantInfo?> GetByIdAsync(string tenantId, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			throw new ArgumentException("Tenant ID cannot be null or whitespace.", nameof(tenantId));
		}

		var utcNow = _timeProvider.GetUtcNow();

		// Check cache first
		if (_cache.TryGetValue(tenantId, out var entry) && !entry.IsExpired(utcNow))
		{
			return entry.Value;
		}

		// Cache miss or expired - fetch from inner store
		var tenant = await _innerStore.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);

		// Update cache
		var newEntry = new CacheEntry
		{
			Value = tenant,
			ExpiresAt = utcNow.Add(_cacheTtl)
		};

		_cache[tenantId] = newEntry;

		return tenant;
	}
}

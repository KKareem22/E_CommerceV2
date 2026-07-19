using E_CommerceV2.Domain.Contracts;
using StackExchange.Redis;

namespace E_CommerceV2.Infrastructure.Repositories
{
    internal class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string cacheKey)
        {
            var value = await _database.StringGetAsync(cacheKey);
            return value.IsNullOrEmpty ? null : value.ToString();
        }

        public async Task SetAsync(string cacheKey, string value, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            await _database.StringSetAsync(cacheKey, value, timeToLive ?? TimeSpan.FromDays(2));
        }
    }
}

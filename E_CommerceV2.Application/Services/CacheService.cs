using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Domain.Contracts;
using System.Text.Json;

namespace E_CommerceV2.Application.Services
{
    internal class CacheService : ICacheService
    {
        private readonly ICacheRepository _cacheRepository;

        public CacheService(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }
        public async Task<string?> GetDataAsync(string cacheKey)
        => await _cacheRepository.GetAsync(cacheKey);

        public async Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var JsonValue = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await _cacheRepository.SetAsync(cacheKey, JsonValue, timeToLive, ct);
        }
    }
}

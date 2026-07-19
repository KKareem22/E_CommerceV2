namespace E_CommerceV2.Domain.Contracts
{
    public interface ICacheRepository
    {
        Task<string?> GetAsync(string cacheKey);
        Task SetAsync(string cacheKey, string value, TimeSpan? timeToLive = default, CancellationToken ct = default);
    }
}

using E_CommerceV2.Application.Common;
using E_CommerceV2.Application.Dtos.Baskets;

namespace E_CommerceV2.Application.Contracts
{
    public interface IBasketService
    {
        Task<Result<BasketDto>> GetBasketByIdAsync(string Id, CancellationToken ct = default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TLV = default, CancellationToken ct = default);
        Task<Result<bool>> DeleteBasketAsync(string Id, CancellationToken ct);
    }
}

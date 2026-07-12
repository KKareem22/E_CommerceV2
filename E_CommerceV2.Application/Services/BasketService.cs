using AutoMapper;
using E_CommerceV2.Application.Common;
using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Application.Dtos.Baskets;
using E_CommerceV2.Domain.Contracts;
using E_CommerceV2.Domain.Entites.Basket;

namespace E_CommerceV2.Application.Services
{
    internal class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TLV = null, CancellationToken ct = default)
        {
            var customerBasket = _mapper.Map<CustomerBasket>(basket);
            var result = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket, TLV, ct);
            return result == null ? Result<BasketDto>.Faile(Error.Failure("Basket Create.Failure", "Can Not Create or Update This Basket ."))
                : Result<BasketDto>.OK(basket);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string Id, CancellationToken ct)
        {
            var result = await _basketRepository.DeleteBasketAsync(Id, ct);
            return result ? Result<bool>.OK(true) : Result<bool>.Faile(Error.Failure("Basket Delete.Failure", "Can Not Delete This Basket"));
        }

        public async Task<Result<BasketDto>> GetBasketByIdAsync(string Id, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketByIdAsync(Id, ct);
            return basket == null ? Error.NotFound() : _mapper.Map<BasketDto>(basket);
        }
    }
}

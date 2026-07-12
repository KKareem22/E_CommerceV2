using AutoMapper;
using E_CommerceV2.Application.Dtos.Baskets;
using E_CommerceV2.Domain.Entites.Basket;

namespace E_CommerceV2.Application.Profiles
{
    internal class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();
        }
    }
}

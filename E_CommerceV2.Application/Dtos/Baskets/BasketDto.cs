namespace E_CommerceV2.Application.Dtos.Baskets
{
    public class BasketDto
    {
        public string Id { get; set; }
        public ICollection<BasketItemDto> BasketItems { get; set; }
    }
}

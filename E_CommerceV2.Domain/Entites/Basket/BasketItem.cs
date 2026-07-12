namespace E_CommerceV2.Domain.Entites.Basket
{
    public class BasketItem
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = default!;
        public decimal Price { get; set; }
        public string PictureUrl { get; set; } = default!;
        public int Quantity { get; set; }

    }
}

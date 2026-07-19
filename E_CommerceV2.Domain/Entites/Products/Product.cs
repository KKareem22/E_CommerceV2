using E_CommerceV2.Domain.Common;

namespace E_CommerceV2.Domain.Entites.Products
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public string PictureUrl { get; set; } = default!;
        public string Description { get; set; } = default!;
        public ProductBrand Brand { get; set; } = default!;
        public int BrandId { get; set; }

        public ProductType Type { get; set; } = default!;
        public int TypeId { get; set; }
    }
}

using E_CommerceV2.Domain.Common;

namespace E_CommerceV2.Domain.Entites.Products
{
    public class ProductType : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
    }
}

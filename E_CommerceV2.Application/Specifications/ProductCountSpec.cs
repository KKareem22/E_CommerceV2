using E_CommerceV2.Application.Common;
using E_CommerceV2.Domain.Entites.Products;

namespace E_CommerceV2.Application.Specifications
{
    internal class ProductCountSpec : BaseSpecification<Product, int>
    {
        public ProductCountSpec(ProductQueryParams queryParams) : base(p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId.Value)
            && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId.Value)
            && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {

        }
    }
}

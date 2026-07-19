using AutoMapper;
using E_CommerceV2.Application.Common;
using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Application.Dtos.Products;
using E_CommerceV2.Application.Specifications;
using E_CommerceV2.Domain.Contracts;
using E_CommerceV2.Domain.Entites.Products;

namespace E_CommerceV2.Application.Services
{
    internal class ProductService : IProductSevice
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var data = mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.OK(data);
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(queryParams);
            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(spec, ct);
            var data = mapper.Map<IReadOnlyList<ProductDto>>(products);
            var countSpec = new ProductCountSpec(queryParams);

            var cout = await unitOfWork.GetRepository<Product, int>().CountAsync(countSpec, ct);
            var result = new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, cout, data);
            return Result<PaginatedResult<ProductDto>>.OK(result);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            var data = mapper.Map<IReadOnlyList<TypeDto>>(types);
            return Result<IReadOnlyList<TypeDto>>.OK(data);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(id);
            var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec, ct);
            if (product is null)
                return Error.NotFound("Product.NotFound", $"Product with Id={id} is not found");

            return mapper.Map<ProductDto>(product);
        }
    }
}

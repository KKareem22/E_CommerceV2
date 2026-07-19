using E_CommerceV2.API.Attribute;
using E_CommerceV2.Application.Common;
using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Application.Dtos.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceV2.API.Controllers
{
    public class ProductsController : ApiBaseController
    {
        private readonly IProductSevice productSevice;

        public ProductsController(IProductSevice productSevice)
        {
            this.productSevice = productSevice;
        }
        #region GetAllProduct
        [HttpGet]
        [RedisCache(90)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParams queryParams, CancellationToken ct)
        {
            var result = await productSevice.GetAllProductAsync(queryParams, ct);
            return ToActionResult(result);

        }
        #endregion

        #region Get Product by Id
        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetProductById(int id, CancellationToken ct)
        {
            var product = await productSevice.GetProductByIdAsync(id, ct);
            return ToActionResult(product);
        }
        #endregion
        #region Get All Brands
        [HttpGet("brands")]
        [RedisCache(90)]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            var brands = await productSevice.GetAllBrandsAsync(ct);
            return ToActionResult(brands);
        }
        #endregion
        #region Get All Types
        [HttpGet("types")]
        [RedisCache]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var result = await productSevice.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }
        #endregion



    }
}

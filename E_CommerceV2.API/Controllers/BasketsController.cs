using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Application.Dtos.Baskets;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceV2.API.Controllers
{

    public class BasketsController : ApiBaseController
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }
        #region Get Basket By Id

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BasketDto>> GetBasketById(string id, CancellationToken ct = default)
        {
            var result = await _basketService.GetBasketByIdAsync(id, ct);
            return ToActionResult(result);
        }
        #endregion

        #region Create or Update Basket
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket, CancellationToken ct)
        {
            var result = await _basketService.CreateOrUpdateBasketAsync(basket, ct: ct);
            return ToActionResult(result);
        }
        #endregion
        #region Delete Basket
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id, CancellationToken ct)
        {
            var result = await _basketService.DeleteBasketAsync(id, ct);
            return ToActionResult(result);
        }
        #endregion


    }
}

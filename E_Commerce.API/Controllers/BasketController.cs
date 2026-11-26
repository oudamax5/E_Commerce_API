using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Baskets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{

    public class BasketController : ApiBaseController
    {
        private readonly IBasketServices basketServices;

        public BasketController(IBasketServices basketServices)
        {
            this.basketServices = basketServices;
        }
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BasketDto),StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketDto>> GetBasket(string id)
        {
            var result = await basketServices.GetBasketAsync(id);
            return ToActionResult(result);
        }
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket)
        {
            var result = await basketServices.CreateOrUpdateBasketAsync(basket);
            return ToActionResult(result);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>>DeleteBasket(string id)
        {
            var result = await basketServices.DeleteBasketAsync(id);
            return ToActionResult(result);
        }
    }
}

using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s.Baskets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ApiBaseController
    {
        private readonly IBasketServices basketServices;

        public BasketController(IBasketServices basketServices )
        {
            this.basketServices = basketServices;
        }

        [HttpGet("{Id}")]   
        public async Task <ActionResult<BasketDto>> GetBasket (string Id , CancellationToken ct)
        {
            var basket = await basketServices.GetBasketAsync (Id,ct);
            return ToActionResult(basket);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreatOrUpdateBasket(BasketDto basket, CancellationToken ct)
        {
            var resultbasket = await basketServices.CreateOrUpdateBasketAsync(basket, ct);
            return ToActionResult(resultbasket);

        }


        [HttpDelete("{Id}")]
        public async Task<ActionResult<bool>> DeleteBAsket (string Id, CancellationToken ct)
        {
            var result = await basketServices.DeleteBasketAsync(Id, ct);

            return ToActionResult(result);

        }
    }
}

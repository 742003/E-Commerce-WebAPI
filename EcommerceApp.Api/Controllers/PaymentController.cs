using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s.Baskets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Api.Controllers
{
    public class PaymentController : ApiBaseController
    {
        private readonly IPaymentServices paymentServices;

        public PaymentController(IPaymentServices paymentServices)
        {
            this.paymentServices = paymentServices;
        }



        [Authorize]
        [HttpPost("{basketId}")]
         public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent (string basketId, CancellationToken ct)
         {
            var Result =  await paymentServices.CreateOrUpdatePaymentIntentAsync(basketId, ct); 
            return ToActionResult(Result);
         }

    }
}

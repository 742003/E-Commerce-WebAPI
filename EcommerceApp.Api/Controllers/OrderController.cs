using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.DTO_s.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.Api.Controllers
{

    public class OrderController : ApiBaseController
    {
        private readonly IOrderServices orderServices;

        public OrderController(IOrderServices orderServices)
        {
            this.orderServices = orderServices;
        }



        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder([FromBody] OrderDto orderDto, [FromQuery] string email, CancellationToken ct)
        {
            return ToActionResult(await orderServices.CreateOrderAsync(orderDto, email, ct));
        }






        [HttpGet("deliverymethod")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethods(CancellationToken ct)
        {
            return ToActionResult(await orderServices.GetAllDeliveryMethodAsync(ct));
        }


        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrderByEmail([FromQuery] string email, CancellationToken ct)
        {
            return ToActionResult(await orderServices.GetAllOrderByEmailAsync(email, ct));
        }


        [Authorize]
        [HttpGet("{id:Guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdAndEmail(Guid id, [FromQuery]string email, CancellationToken ct)
        {
            return ToActionResult(await orderServices.GetOrderByIdAndEmailAsync(id,email,ct));
        }


    }
}

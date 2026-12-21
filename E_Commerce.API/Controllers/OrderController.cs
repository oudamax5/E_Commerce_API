using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

public class OrderController : ApiBaseController
{
    private readonly IOrderServices orderServices;

    public OrderController(IOrderServices orderServices)
    {
        this.orderServices = orderServices;
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
    {
        return ToActionResult(await orderServices.CreateOrderAsync(orderDto, GetEmailFromToken()));
    }
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrderForUserAsync()
    {
        return ToActionResult(await orderServices.GetAllOrderForUserAsync(GetEmailFromToken()));
    }
    [Authorize]
    [HttpGet("{Id:Guid}")]
    public async Task<ActionResult<OrderToReturnDto>> GetOrderForUserByIdAsync(Guid id)
    {
        return ToActionResult(await orderServices.GeOrderByIdAndEmailForUserAsync(id,GetEmailFromToken()));
    }
    [AllowAnonymous]
    [HttpGet("DeliveryMethod")]
    public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync()
    {
        return ToActionResult(await orderServices.GetDeliveryMethodAsync());
    }
}




using E_Commerce.Application.Common;
using E_Commerce.Application.Dtos.Order;

namespace E_Commerce.Application.Contract;

public interface IOrderServices
{
    Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email);
    Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrderForUserAsync(string email);
    Task<Result<OrderToReturnDto>> GeOrderByIdAndEmailForUserAsync(Guid Id,string email);
    Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync();
}

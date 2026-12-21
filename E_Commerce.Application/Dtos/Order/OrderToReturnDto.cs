

using E_Commerce.Application.Dtos.Identity;
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Dtos.Order;

public class OrderToReturnDto
{
    public Guid Id { get; set; }
    public string BuyerEmail { get; set; } = default!;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
    public AddressDto ShipToAddress { get; set; } = default!;
    public string DeliveryMethod { get; set; } = default!;
    public decimal DeliveryMethodCost { get; set; } = default!;
    public string Status { get; set; } = default!;
    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }
    public ICollection<OrderItemDto> Items { get; set; } = default!;



}

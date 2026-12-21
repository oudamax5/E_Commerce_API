

using E_Commerce.Application.Dtos.Identity;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Application.Dtos.Order;

public class OrderDto
{
    [Required]
    public string BasketId { get; set; } = default!;
    [Required]
    public int DeliveryMethodId { get; set; }
    [Required]
    public AddressDto ShipToAddress { get; set; } = default!;
}


using E_Commerce.Domain.Entities.Baskets;

namespace E_Commerce.Application.Dtos.Baskets;

public class BasketDto
{
    public string Id { get; set; } = default!;
    public ICollection<BasketItemsDto> Items { get; set; } = [];
}

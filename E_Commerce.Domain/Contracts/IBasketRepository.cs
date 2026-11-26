
using E_Commerce.Domain.Entities.Baskets;

namespace E_Commerce.Domain.Contracts;

public interface IBasketRepository
{
    Task<CustomerBasket?> GetBasketAsync(string BasketId);
    Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket Basket, TimeSpan? TTL = default);
    Task<bool> DeleteBasketAsync(string BasketId);
}

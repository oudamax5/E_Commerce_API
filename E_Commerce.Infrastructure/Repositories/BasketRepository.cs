

using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;
using StackExchange.Redis;
using System.Text.Json;

namespace E_Commerce.Infrastructure.Repositories;

public class BasketRepository : IBasketRepository
{
    private readonly IDatabase _database;
    public BasketRepository(IConnectionMultiplexer connection)
    {
        _database = connection.GetDatabase();
    }
    public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket Basket, TimeSpan? TTL = null)
    {
       var value = JsonSerializer.Serialize(Basket);
        var result = await _database.StringSetAsync(Basket.Id, value, TTL ?? TimeSpan.FromDays(7));
        return result ? Basket : null;
    }

    public async Task<bool> DeleteBasketAsync(string BasketId)
    {
       return await _database.KeyDeleteAsync(BasketId);
    }

    public async Task<CustomerBasket?> GetBasketAsync(string BasketId)
    {
        var Basket = await _database.StringGetAsync(BasketId);
        return Basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(Basket!);
    }
}



using E_Commerce.Application.Common;
using E_Commerce.Application.Dtos.Baskets;

namespace E_Commerce.Application.Contract;

public interface IBasketServices
{
    Task<Result<BasketDto>> GetBasketAsync(string basketid);
    Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket,TimeSpan? TTL =default);
    Task<Result<bool>>DeleteBasketAsync(string basketid);
}

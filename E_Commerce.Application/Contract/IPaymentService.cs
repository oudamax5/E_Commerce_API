
using E_Commerce.Application.Common;
using E_Commerce.Application.Dtos.Baskets;

namespace E_Commerce.Application.Contract;

public interface IPaymentService
{
    Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string BasketId);
    Task UpdatePaymentReceviedIntentAsync(string paymentIntentId);
    Task UpdatePaymentFailedIntentAsync(string paymentIntentId);
}

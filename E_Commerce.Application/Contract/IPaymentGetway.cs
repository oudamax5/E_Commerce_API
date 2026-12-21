
using E_Commerce.Application.Common;

namespace E_Commerce.Application.Contract;

public interface IPaymentGetway
{
    Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount, string currency);
    Task<PaymentIntentResult> UpdatePaymentIntentAsync(decimal amount, string PaymentIntentId);
}

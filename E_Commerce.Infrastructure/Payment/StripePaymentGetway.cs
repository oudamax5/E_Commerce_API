

using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using Microsoft.Extensions.Options;
using Stripe;

namespace E_Commerce.Infrastructure.Payment;

internal class StripePaymentGetway : IPaymentGetway
{
    private readonly PaymentGetwaySetting _Setting;
    private readonly PaymentIntentService paymentIntentService = new();

    public StripePaymentGetway(IOptions<PaymentGetwaySetting> setting)
    {
        _Setting = setting.Value;
        StripeConfiguration.ApiKey = _Setting.SecretKey;
    }

    public async Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount, string currency)
    {
        var option = new PaymentIntentCreateOptions
        {
            Amount = (long)(amount * 100),
            Currency = currency.ToLower(),
            AllowedPaymentMethodTypes = ["card"]
        };
        var intent = await paymentIntentService.CreateAsync(option);
        return new PaymentIntentResult(intent.ClientSecret, intent.Id);
    }

    public async Task<PaymentIntentResult> UpdatePaymentIntentAsync(decimal amount, string PaymentIntentId)
    {
        var option = new PaymentIntentUpdateOptions
        {
            Amount = (long)(amount * 100)
        };
        var intent = await paymentIntentService.UpdateAsync(PaymentIntentId,option);
        return new PaymentIntentResult(intent.ClientSecret, intent.Id);
    }
}

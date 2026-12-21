

namespace E_Commerce.Application.Common;

public class PaymentGetwaySetting
{
    public string SecretKey { get; set; } = default!;
    public string DefaultCurrency { get; set; } = default!;
    public string WebhookSeceret { get; set; } = default!;
}

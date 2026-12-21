
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Specifications;

public class OrderWithPaymentIntentIdSpec : BaseSpecifications<Order,Guid>
{
    public OrderWithPaymentIntentIdSpec(string PaymentIntentId) : base(o => o.PaymentIntentId == PaymentIntentId)
    {

    }
}

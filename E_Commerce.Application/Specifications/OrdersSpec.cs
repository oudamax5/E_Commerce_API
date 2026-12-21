
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Specifications;

public class OrdersSpec : BaseSpecifications<Order,Guid>
{
    public OrdersSpec(string email) : base(x=>x.BuyerEmail == email)
    {
        AddInclude(x => x.DeliveryMethod);
        AddInclude(x => x.Items);
        AddOrderByDesc(x => x.OrderDate);
    }
    public OrdersSpec(Guid Id,string email) : base(x => x.BuyerEmail == email&& x.Id == Id)
    {
        AddInclude(x => x.DeliveryMethod);
        AddInclude(x => x.Items);
       
    }
    
}

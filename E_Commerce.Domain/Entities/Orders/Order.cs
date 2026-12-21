

using E_Commerce.Domain.Entities.Coomon;

namespace E_Commerce.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {
        public Order()
        {
            
        }
        public Order(string buyerEmail, OrderAddress shipToAddress, DeliveryMethod deliveryMethod, ICollection<OrderItem> items, decimal supTotal, string paymentIntentId)
        {
            BuyerEmail = buyerEmail;
            ShipToAddress = shipToAddress;
            DeliveryMethod = deliveryMethod;
            Items = items;
            SupTotal = supTotal;
            PaymentIntentId = paymentIntentId;
        }

        public string BuyerEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; }  = OrderStatus.pending;
        public OrderAddress ShipToAddress { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public int DeliveryMethodId { get; set; }
        public ICollection<OrderItem> Items { get; set; } = [];
        public decimal SupTotal { get; set; }
        public decimal Total() => SupTotal + (DeliveryMethod?.Cost ?? 0);
        public string PaymentIntentId { get; set; }
    }
}

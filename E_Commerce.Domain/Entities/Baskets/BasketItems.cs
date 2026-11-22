

namespace E_Commerce.Domain.Entities.Baskets
{
    public class BasketItems
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public Decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}

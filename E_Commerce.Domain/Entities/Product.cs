

using E_Commerce.Domain.Entities.Coomon;

namespace E_Commerce.Domain.Entities;

public class Product :BaseEntity<int>
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string PictureUrl { get; set; } = default!;
    public decimal Price { get; set; }
    public ProductBrand ProductBrand { get; set; } = default!;
    public int ProductBrandId { get; set; }
    public ProductType productType { get; set; } = default!;
    public int productTypeId { get; set; }
}

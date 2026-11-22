
using E_Commerce.Domain.Entities.Coomon;

namespace E_Commerce.Domain.Entities;

public class ProductType : BaseEntity<int>
{
    public string Name { get; set; } = default!;
    
}



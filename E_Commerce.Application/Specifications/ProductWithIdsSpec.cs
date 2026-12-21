

using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Specifications;

public class ProductWithIdsSpec : BaseSpecifications<Product,int>
{
    public ProductWithIdsSpec(HashSet<int> productIds):base(p=>productIds.Contains(p.Id))
    {
        
    }
}

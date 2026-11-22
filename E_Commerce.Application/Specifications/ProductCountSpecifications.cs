using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities;


namespace E_Commerce.Application.Specifications;

public class ProductCountSpecifications : BaseSpecifications<Product,int>
{
    public ProductCountSpecifications(ProductQueryParam queryParam)
        : base(p => (!queryParam.BrandId.HasValue || p.ProductBrandId == queryParam.BrandId.Value)
        && (!queryParam.TypeId.HasValue || p.productTypeId == queryParam.TypeId.Value)
        && (string.IsNullOrEmpty(queryParam.SearchValue) || p.Name.ToLower().Contains(queryParam.SearchValue.ToLower())))
    {
        
    }
}

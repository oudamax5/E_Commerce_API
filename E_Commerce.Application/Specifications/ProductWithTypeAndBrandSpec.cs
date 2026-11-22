

using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Specifications
{
    public class ProductWithTypeAndBrandSpec : BaseSpecifications<Product, int>
    {
        public ProductWithTypeAndBrandSpec(ProductQueryParam queryParam)
            : base(p => (!queryParam.BrandId.HasValue || p.ProductBrandId == queryParam.BrandId.Value)
            && (!queryParam.TypeId.HasValue || p.productTypeId == queryParam.TypeId.Value)
            && (string.IsNullOrEmpty(queryParam.SearchValue) || p.Name.ToLower().Contains(queryParam.SearchValue.ToLower())))
        {
            AddInclude(x => x.productType);
            AddInclude(x => x.ProductBrand);


            switch (queryParam.Sorting)
            {
                case ProductSortingOption.NameAsc:
                    AddOrderBy(x => x.Name);
                    break;
                case ProductSortingOption.NameDesc:
                    AddOrderByDesc(x => x.Name);
                    break;
                case ProductSortingOption.PriceAsc:
                    AddOrderBy(x => x.Price);
                    break;
                case ProductSortingOption.PriceDesc:
                    AddOrderByDesc(x => x.Price);
                    break;
                default:
                    AddOrderBy(x => x.Id);
                    break;
            }

            AddPagination(queryParam.pageSize, queryParam.PageIndex);


        }
        public ProductWithTypeAndBrandSpec(int id) : base(x => x.Id == id)
        {
            AddInclude(x => x.productType);
            AddInclude(x => x.ProductBrand);
        }
    }
}

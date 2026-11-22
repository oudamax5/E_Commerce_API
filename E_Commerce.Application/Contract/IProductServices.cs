
using E_Commerce.Application.Common;
using E_Commerce.Application.Dtos.Product;

namespace E_Commerce.Application.Contract;

public interface IProductServices
{
    Task<Result<PaginatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParam queryParam);
    Task<Result<ProductDto>> GetProductByIdAsync(int id);
    Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandAsync();
    Task<Result<IReadOnlyList<TypeDto>>> GetAllTypeAsync();

}

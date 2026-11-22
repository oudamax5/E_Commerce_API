

using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Product;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services;

public class ProductServices : IProductServices
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductServices(IUnitOfWork unitOfWork,IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandAsync()
    {
        var Brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
        var data = _mapper.Map<IReadOnlyList<BrandDto>>(Brands);
        return Result<IReadOnlyList<BrandDto>>.OK(data);
    }

    public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParam queryParam)
    {
        var spec = new ProductWithTypeAndBrandSpec(queryParam);
        var SpecCount = new ProductCountSpecifications(queryParam);
        var Count = await _unitOfWork.GetRepository<Product, int>().CountAsync(SpecCount);
        var Product = _mapper.Map<IReadOnlyList<ProductDto>>(await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec));
        var Result = new PaginatedResult<ProductDto>(queryParam.PageIndex, queryParam.pageSize, Count, Product);
        return Result<PaginatedResult<ProductDto>>.OK(Result);
    }

    public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypeAsync()
    {
        var Types = _mapper.Map<IReadOnlyList<TypeDto>>(await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync());
        return Result<IReadOnlyList<TypeDto>>.OK(Types);
    }

    public async Task<Result<ProductDto>> GetProductByIdAsync(int id)
    {
        var spec = new ProductWithTypeAndBrandSpec(id);
        var Product = await _unitOfWork.GetRepository <Product,int>().GetByIdAsync(spec);
        if (Product == null) return Result<ProductDto>.Fail(Error.NotFound("Product Not Found", $"Product With Id {id} Not Found"));
       var Mapping = _mapper.Map<ProductDto>(Product);
        return Result<ProductDto>.OK(Mapping);

    }
}

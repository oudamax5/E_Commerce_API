using E_Commerce.API.Attributes;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace E_Commerce.API.Controllers;

public class ProductController : ApiBaseController
{
    private readonly IProductServices _productServices;
    public ProductController(IProductServices productServices)
    {
        _productServices = productServices;
    }

    [HttpGet]
    [RedisCashe(60)]
    public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProduct([FromQuery] ProductQueryParam queryParam)
    {
        var result = await _productServices.GetAllProductAsync(queryParam);
        return ToActionResult(result);
    }
    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetBroductById(int id)
    {
        var result = await _productServices.GetProductByIdAsync(id);
        return ToActionResult(result);
    }
    [HttpGet("Brands")]
    public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands()
    {
        var result = await _productServices.GetAllBrandAsync();
        return ToActionResult(result);
    }
    [HttpGet("Types")]
    public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes()
    {
        var result = await _productServices.GetAllTypeAsync();
        return ToActionResult(result);
    }
}


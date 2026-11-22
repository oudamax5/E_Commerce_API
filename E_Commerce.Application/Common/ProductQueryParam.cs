

namespace E_Commerce.Application.Common;

public class ProductQueryParam
{
    public int? BrandId { get; set; }
    public int? TypeId { get; set; }
    public string? SearchValue { get; set; }
    public ProductSortingOption? Sorting { get; set; }
    public int PageIndex { get; set; } = 1;
    private const int DefaultPageSize = 5;
    private const int MaxPageSize = 10;
    private int PageSize = DefaultPageSize;
    public int  pageSize
    {
        get => PageSize;
        set => PageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? DefaultPageSize : value);
    }
}

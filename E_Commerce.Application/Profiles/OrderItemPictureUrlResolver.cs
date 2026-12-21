

using AutoMapper;
using E_Commerce.Application.Dtos.Order;
using E_Commerce.Domain.Entities.Orders;
using Microsoft.Extensions.Options;
using static E_Commerce.Application.Profiles.PictureUrlResolver;

namespace E_Commerce.Application.Profiles;

public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
{
    private readonly UrlSetting urlSetting;

    public OrderItemPictureUrlResolver(IOptions<UrlSetting> options)
    {
        urlSetting = options.Value;

    }
    public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
    {
        var baseurl = urlSetting.BaseUrl.TrimEnd('/');
        var path = source.Product.PictureUrl.TrimStart('/');
        return $"{baseurl}/File/{path}";
    }
}

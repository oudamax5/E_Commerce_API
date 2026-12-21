

using AutoMapper;
using E_Commerce.Application.Dtos.Identity;
using E_Commerce.Application.Dtos.Order;
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto,OrderAddress>().ReverseMap();
            CreateMap<Order, OrderToReturnDto>()
                .ForMember(desc => desc.DeliveryMethod, scr => scr.MapFrom(scr => scr.DeliveryMethod.ShortName))
                .ForMember(desc => desc.DeliveryMethodCost, scr => scr.MapFrom(scr => scr.DeliveryMethod.Cost));
            CreateMap<OrderItem, OrderItemDto>()
                 .ForMember(desc => desc.ProductId, scr => scr.MapFrom(scr => scr.Product.ProductId))
                 .ForMember(desc => desc.ProductName, scr => scr.MapFrom(scr => scr.Product.ProductName))
                 .ForMember(desc => desc.PictureUrl, scr => scr.MapFrom<OrderItemPictureUrlResolver>());

            CreateMap<DeliveryMethod, DeliveryMethodDto>();


        }
    }
}

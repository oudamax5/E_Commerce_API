

using AutoMapper;
using E_Commerce.Application.Dtos.Product;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            ProductMapper();
        }
        private void ProductMapper()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(desc => desc.ProductBrand, opt => opt.MapFrom(scr => scr.ProductBrand.Name))
                .ForMember(desc => desc.ProductType, opt => opt.MapFrom(scr => scr.productType.Name))
                .ForMember(desc => desc.PictureUrl, opt => opt.MapFrom<PictureUrlResolver>());
                
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();
        }
    }
  
    
}

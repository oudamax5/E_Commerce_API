using AutoMapper;
using E_Commerce.Application.Dtos.Product;
using E_Commerce.Domain.Entities;
using Microsoft.Extensions.Options;


namespace E_Commerce.Application.Profiles
{
    public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
    {
        private readonly UrlSetting urlSetting;
        public PictureUrlResolver(IOptions<UrlSetting> options)
        {
            urlSetting  = options.Value;
        }
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
           var baseurl = urlSetting.BaseUrl.TrimEnd('/');
            var path = source.PictureUrl.TrimStart('/');
            return $"{baseurl}/File/{path}";
        }
        public class UrlSetting
        {
            public string BaseUrl { get; set; }
        }
    }
}


using E_Commerce.Application.Contract;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application.Extension;

public static class ApplicationServicesRegistretion
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(x => { }, typeof(ApplicationServicesRegistretion).Assembly);
        services.AddScoped<IProductServices, ProductServices>();
        services.AddScoped<IBasketServices, BasketServices>();
        services.AddScoped<IAuthenticationServices, AuthenticationServices>();
        services.AddSingleton<ICasheServices, CasheServices>();
        services.AddScoped<IOrderServices, OrderServices>();
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }
}



using E_Commerce.Application.Contract;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.DataSeeding;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using E_Commerce.Infrastructure.Identity.Services;
using E_Commerce.Infrastructure.Payment;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace E_Commerce.Infrastructure.Data.Extension;

public static class InfrastructureRegisteration
{
    public static IServiceCollection RegisterInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddDbContext<ECommerceDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });
        services.AddDbContext<StoreIdentityDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
        });
        services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
        services.AddKeyedScoped<IDataSeeder, IdentityDataSeeder>("Identity");
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IIdentityServices, IdentityServices>();
        services.AddScoped(typeof(IGenericRepository<,>),typeof(GenericRepository<,>));
        services.AddSingleton<IConnectionMultiplexer>(Config =>
        {
            return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!);
        });
        services.AddScoped<IBasketRepository, BasketRepository>();
        services.AddScoped<ITokenServices, TokenServices>();
        services.AddSingleton<ICasheRepository, CasheRepository>();
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<StoreIdentityDbContext>();
        var JwtSetting = configuration.GetSection("Jwt").Get<JwtSetting>()
                         ?? throw new InvalidOperationException("Jwt Setting Is Messing");

        services.AddAuthentication(opt =>
        {
            opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

        }).AddJwtBearer(opt =>
        {
            opt.SaveToken = true;
            opt.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidIssuer = JwtSetting.Issure,
                ValidateAudience = true,
                ValidAudience = JwtSetting.Audience,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSetting.SecretKey)),
                ClockSkew = TimeSpan.Zero

            };
        });
        services.AddSingleton<IPaymentGetway, StripePaymentGetway>();
        return services;
    }
}

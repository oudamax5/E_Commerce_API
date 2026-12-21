using E_Commerce.API.Extension;
using E_Commerce.Application.Common;
using E_Commerce.Application.Extension;
using E_Commerce.Infrastructure.Data.Extension;
using E_Commerce.Infrastructure.Identity.Services;
using Microsoft.Extensions.FileProviders;
using static E_Commerce.Application.Profiles.PictureUrlResolver;

namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.Configure<UrlSetting>(builder.Configuration.GetSection("UrlSetting"));
            builder.Services.Configure<JwtSetting>(builder.Configuration.GetSection("Jwt"));
            builder.Services.Configure<PaymentGetwaySetting>(builder.Configuration.GetSection("Stripe"));
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.RegisterInfrastructure(builder.Configuration);
            builder.Services.AddApplicationServices();
            var app = builder.Build();
            await app.SeedAndMigrate();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStaticFiles(new StaticFileOptions()
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "File")),
                RequestPath = "/File"

            });
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

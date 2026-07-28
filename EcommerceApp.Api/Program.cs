
using EcommerceApp.Api.Extentions;
using EcommerceAPP.Application;
using EcommerceAPP.Application.Profiles;
using EcommerceAPP.Application.Services;
using EcommerceAPP.Infrastructure;
using EcommerceAPP.Infrastructure.Data;
using EcommerceAPP.Infrastructure.Payments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.FileProviders.Physical;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace EcommerceApp.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddInfrasstructureServices(builder.Configuration);
            builder.Services.AddApplicationServices();  
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.Configure<UrlSettings>(builder.Configuration.GetSection("UrlSettings"));
            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JWT"));
            builder.Services.Configure<PaymentgateWaySettings>(builder.Configuration.GetSection("Stripe"));



            var app = builder.Build();

            await app.MigrationAndSeedAsync();
            // Configure the HTTP request pipeline.

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }


            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath , "Files")),

                RequestPath = "/Files"
            });

            app.UseHttpsRedirection();

            app.UseAuthentication();  
            
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}

using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.Profiles;
using EcommerceAPP.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Application
{
    public static class ApplicationServicesRegisteration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => c.AddProfile(new ProductProfile()),typeof(ApplicationServicesRegisteration).Assembly);
            services.AddScoped<IproductServices, ProductServices>();
            services.AddScoped<IBasketServices, BasketServices>();  
            services.AddSingleton<ICacheServices, CacheServices>(); 

            services.AddScoped<IIdentityServices, IdentityServices>();
            services.AddScoped<IAuthenticationServices, AuthenticationServices>();
            services.AddScoped<ITokenServices , TokenServices>();
            services.AddScoped<IOrderServices , OrderServices>();
            services.AddScoped<IPaymentServices , PaymentServices>();



            return services;

        }
    }
}

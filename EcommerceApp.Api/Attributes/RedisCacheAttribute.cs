using EcommerceAPP.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Text;

namespace EcommerceApp.Api.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSec;

        public RedisCacheAttribute(int DurationInSec)
        {
            _durationInSec = DurationInSec; 
                
        }

        public override async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
           var cacheservice = context.HttpContext.RequestServices.GetRequiredService<ICacheServices>(); 
            var cachekey = CreateCacheKey(context.HttpContext.Request);
            //// Get Cache && Check 
            var cache = await cacheservice.GetAsync(cachekey);

            if (!string.IsNullOrEmpty(cache)) 
            {
                context.Result = new ContentResult()
                {
                    Content = cache,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK,
                };

                return;
            }
            //// if Not Existe 
            /// Next
           
            var Excuted = await next.Invoke();
            if (Excuted.Result is OkObjectResult { Value:not null} ok ) 
                await cacheservice.SetAsync(cachekey, ok.Value,TimeSpan.FromSeconds(_durationInSec));
                
            return;
        }


         //-----------------------------------------------------------------------------------------------


        private static string CreateCacheKey(HttpRequest request)
        {

            //Path ==> //api/product? 

            var Key = new StringBuilder();
            Key.Append(request.Path).Append("?");

            foreach (var (key, value) in request.Query.OrderBy(Q => Q.Key)) 
            { 
             Key.Append(key).Append("=").Append(value).Append("&");
            }
            return Key.ToString();  
        } 
    }
}

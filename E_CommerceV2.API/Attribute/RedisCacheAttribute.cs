using E_CommerceV2.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_CommerceV2.API.Attribute
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _duration;

        public RedisCacheAttribute(int duration = 60)
        {
            _duration = duration;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //Get Cache From Services
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            var data = await cacheService.GetDataAsync(cacheKey);
            //If Data Exists in Cache => Get Data From Cache  + Skip EndPoint
            if (!string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK

                };
                return;

            }
            //If Data Not Exist In Cache => Excute Endpoint + Store Data In cahch :If Result is 200OK +Data
            var excutedContext = await next.Invoke();
            if (excutedContext.Result is OkObjectResult { Value: not null } ok)
            {
                await cacheService.SetDataAsync(cacheKey, ok.Value, TimeSpan.FromSeconds(_duration));

            }


        }
        private static string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            if (request.Query.Any())
            {
                key.Append('?');
                foreach (var (k, v) in request.Query.OrderBy(x => x.Key))
                {
                    key.Append(k).Append('=').Append(v).Append('&');
                }
            }
            return key.ToString();
        }
    }
}

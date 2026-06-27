using Ecom.Api.Helper;
using Microsoft.Extensions.Caching.Memory;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecom.Api.Middleware
{
    public class ExcepitonMiddleware
    {
        private readonly RequestDelegate next;
        private readonly IMemoryCache memoryCache;
        private readonly TimeSpan rateLimtWindow = TimeSpan.FromSeconds(30);

        public ExcepitonMiddleware(RequestDelegate next, IMemoryCache memoryCache)
        {
            this.next = next;
            this.memoryCache = memoryCache;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                ApplySecurity(context);

                if (IsRequestAllowed(context))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                    context.Response.ContentType = "application/json";
                    var respone = new ApiException((int)HttpStatusCode.TooManyRequests,"Too many request .. Please try again later");
                    await context.Response.WriteAsJsonAsync(respone);

                }
                await next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode =(int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var response = new ApiException((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace);
                var json=JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);

            }
        }
        private bool IsRequestAllowed(HttpContext context)
        {
            {
                var ip = context.Connection.RemoteIpAddress.ToString();
                if (ip == null) return false;
                var cashKey = $"Rate : {ip}";
                var dateNow = DateTime.Now;

                var (timesTamp, count) = memoryCache.GetOrCreate(cashKey, entry =>
                    {
                        entry.AbsoluteExpirationRelativeToNow = rateLimtWindow;
                        return (timesTamp: dateNow, count: 0);
                    });
                if (dateNow - timesTamp < rateLimtWindow)
                {
                    if (count > 8)
                    {
                        return false;
                    }
                    memoryCache.Set(cashKey, (timesTamp, count + 1), rateLimtWindow);
                }
                else
                {
                    memoryCache.Set(cashKey, (timesTamp, count), rateLimtWindow);

                }
                return true;


            }
        }

        private void ApplySecurity(HttpContext context)
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-XSS-Protection"] = "1,mode=block";
            context.Response.Headers["X-Frame-Options"] = "DENY";

        }

    }
}

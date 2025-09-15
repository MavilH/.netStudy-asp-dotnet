using MiddlewareDemo.ClientInfoRepository;

namespace MiddlewareDemo.Middleware
{
    public class ClientInfoMiddleware
    {
        private readonly RequestDelegate _next;
        //RequestDelegate sẽ chưa địa chỉ của một phương thức, nên ta có thể lưu địa chỉ của
        //một phương thức vào trong _next
        
        //Các lớp middleware luôn được tạo và chạy dưới dạng singleton và vòng đời của nó
        //sẽ là vòng đời của app


        public ClientInfoMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IClientInfoRepository clientInfoRepository)
        {
            var apiKey = context.Request.Headers["API-Key"].FirstOrDefault();
            if (!string.IsNullOrEmpty(apiKey))
            {
                var clientInfo = clientInfoRepository.GetClientInfo(apiKey);
                if(clientInfo != null)
                {
                    context.Features.Set(clientInfo);
                    await _next(context);
                    return;
                }
                
            }
            context.Response.StatusCode = 401;
            
        }
    }
}

using Microsoft.AspNetCore.Http;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace LojinhaDoZe.Gateway
{
    public class GatewayErrorMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);

                var errorFeature = context.Features.Get<Yarp.ReverseProxy.Forwarder.IForwarderErrorFeature>();
                var isProxyError = errorFeature != null && errorFeature.Error != Yarp.ReverseProxy.Forwarder.ForwarderError.None;

                if (isProxyError || context.Response.StatusCode >= 500)
                    await HandleErrorAsync(context);
            }
            catch (Exception)
            {
                await HandleErrorAsync(context);
            }
        }

        private static async Task HandleErrorAsync(HttpContext context)
        {
            if (context.Response.HasStarted)
                return;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            var responseObj = new
            {
                result = (object)null,
                mensagem = "nao foi possivel realizar essa ação."
            };
            var json = JsonSerializer.Serialize(responseObj);
            await context.Response.WriteAsync(json);
        }
    }
}

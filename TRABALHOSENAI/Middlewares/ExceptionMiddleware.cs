using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Chapter.WebApi.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ArgumentException ex)
            {
                await Responder(context, 400, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado.");
                await Responder(context, 500, "Ocorreu um erro interno no servidor.");
            }
        }

        private static Task Responder(HttpContext context, int status, string mensagem)
        {
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";
            string json = JsonSerializer.Serialize(new { status, mensagem });
            return context.Response.WriteAsync(json);
        }
    }
}

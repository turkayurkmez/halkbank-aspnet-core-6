using System;

namespace ECommerce.Api.Middlewares;

//Named Convention: ASP.NET Mimarisinde, "isme göre konfigürasyon" tekniği kullanılır. Buna göre bir sınıfın ya da metodun isminden o yapının 
//ne olduğu bilgisi elde edilir.

//Örneğin, Middleware ile bitmesi, ASPNET'e bu sınıfın middleware olduğunu anlatır.
public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    public LoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    //InvokeAsync ismi de middleware'in ne yapacağını anlatır:
    public async Task InvokeAsync(HttpContext context, ILogger<LoggingMiddleware> logger)
    {
        logger.LogInformation("1. BİLGİ: İstek, middleware'a geldi...");
        await _next(context);
        logger.LogInformation("4. dikkat: Yanıt döndü. {Method} {Path} -> {StatusCode} ",
        context.Request.Method, context.Request.Path, context.Response.StatusCode);

    }
}

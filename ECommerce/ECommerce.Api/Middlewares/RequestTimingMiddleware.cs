using System;
using System.Diagnostics;

namespace ECommerce.Api.Middlewares;

//Middleware nesnesi her zaman singleton'dur.
public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;
    private readonly DemoLifeTime _demo;
    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        
    }

    //Dolayısıyla eğer Singleton olmayan bir nesneye depedendency ilişkisi varsa, bu nesneyi metot parametresinden alırsınız:
    public async Task InvokeAsync(HttpContext context, DemoLifeTime demo)
    {
        var stopWatch = Stopwatch.StartNew();
        _logger.LogInformation("2. Kronometre başladı...");
        await _next(context);
        stopWatch.Stop();
        _logger.LogInformation("3. Kronemetre durdu. Geçen süre: {Miliseconds} ms", stopWatch.ElapsedMilliseconds);

    }

}

using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
//httpContext (istek, yanıt ve bu eylemlerde kullanılacak detaylar.) içinde olması gereken servisleri kaydeden ve konfigüre eden nesne ve alan.

builder.Services.AddControllers();

var app = builder.Build();
//request pipe-line (sırası) burada başlar:


app.Use(async (context, next) =>
{
    app.Logger.LogInformation("1. BİLGİ: İstek, middleware'a geldi...");
    await next(context);
    app.Logger.LogInformation("4. dikkat: Yanıt döndü. {Method} {Path} -> {StatusCode} ",
    context.Request.Method, context.Request.Path, context.Response.StatusCode);
    

});

app.Use(async (context,next) =>
{
    var stopWatch = Stopwatch.StartNew();
    app.Logger.LogInformation("2. Kronometre başladı...");
    await next(context);
    stopWatch.Stop();
    app.Logger.LogInformation("3. Kronemetre durdu. Geçen süre: {Miliseconds} ms",stopWatch.ElapsedMilliseconds);
} );



app.MapGet("/ping", () => Results.Ok(new { message = "Uygulama ayakta!" }));
app.MapControllers();

app.Run();


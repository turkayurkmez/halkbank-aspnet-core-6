using System.Diagnostics;
using ECommerce.Api;
using ECommerce.Api.Middlewares;
using ECommerce.Api.Options;
using ECommerce.Application.Notifications;
using ECommerce.Application.Services;

var builder = WebApplication.CreateBuilder(args);
//httpContext (istek, yanıt ve bu eylemlerde kullanılacak detaylar.) içinde olması gereken servisleri kaydeden ve konfigüre eden nesne ve alan.

builder.Services.AddControllers();
builder.Services.AddScoped<DemoLifeTime>();

builder.Services.Configure<ShopSettingsOption>(builder.Configuration.GetSection(ShopSettingsOption.Section));

builder.Services.AddSingleton<INotificationChannel, EmailChannel>();
builder.Services.AddSingleton<INotificationChannel, SMSChannel>();
builder.Services.AddSingleton<INotificationChannel, WhatsAppChannel>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddSingleton<ProductService>();

var app = builder.Build();
//request pipe-line (sırası) burada başlar:

//ilk
// app.Use(async (context, next) =>
// {
//     app.Logger.LogInformation("1. BİLGİ: İstek, middleware'a geldi...");
//     await next(context);
//     app.Logger.LogInformation("4. dikkat: Yanıt döndü. {Method} {Path} -> {StatusCode} ",
//     context.Request.Method, context.Request.Path, context.Response.StatusCode);
    

// });

app.Logger.LogInformation($"Varsayılan para birimi: {app.Configuration["ShopSettings:Curency"]}");
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<LoggingMiddleware>();
//ikinci
app.UseMiddleware<RequestTimingMiddleware>();

//üçüncü
app.MapGet("/ping", () => Results.Ok(new { message = "Uygulama ayakta!" }));
app.MapControllers();

app.Run();


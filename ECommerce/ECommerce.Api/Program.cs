using System.Diagnostics;
using System.Text;
using System.Text.Json.Serialization;
using ECommerce.Api;
using ECommerce.Api.Authorization;
using ECommerce.Api.Middlewares;
using ECommerce.Api.OpenApi;
using ECommerce.Api.Options;
using ECommerce.Application.Auth;
using ECommerce.Application.Behaviors;
using ECommerce.Application.Feature.Products.Commands.CreateProduct;
using ECommerce.Application.Mapping;
using ECommerce.Application.Notifications;
using ECommerce.Application.Services;
using ECommerce.Application.Validators;
using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Repositories;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms.Mapping;
using Microsoft.AspNetCore.Components.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;



Log.Logger = new LoggerConfiguration()
                 .WriteTo.Console()
                 .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context,services,configuration) =>
   configuration.ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
        );


//httpContext (istek, yanıt ve bu eylemlerde kullanılacak detaylar.) içinde olması gereken servisleri kaydeden ve konfigüre eden nesne ve alan.

builder.Services.AddControllers()
                .AddJsonOptions(option => option.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddOpenApi(option =>
{
    option.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    option.AddOperationTransformer<AuthorizeOperationTransformer>();
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(
    bearer =>
    {
        bearer.MapInboundClaims = false;
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = JwtService.Issuer,
            ValidateAudience = true,
            ValidAudience = JwtService.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtService.SigningKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateLifetime = true,
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    }
);


builder.Services.AddScoped<DemoLifeTime>();





builder.Services.Configure<ShopSettingsOption>(builder.Configuration.GetSection(ShopSettingsOption.Section));

builder.Services.AddSingleton<INotificationChannel, EmailChannel>(); //Singleton: Yalnızca bir adet instance'i olan nesne.
builder.Services.AddSingleton<INotificationChannel, SMSChannel>();
builder.Services.AddSingleton<INotificationChannel, WhatsAppChannel>();
builder.Services.AddScoped<NotificationService>();//Her http isteği geldiğinde yeniden instance alınan, ama o istek boyunca 
                                                  //aynı instance'ı kullanan nesne.
builder.Services.AddScoped<IProductService, ProductService>();


builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//builder.Services.AddScoped<CreateProductCommandHandler>();
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>();
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
});


var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
//builder.Services.AddVa
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();
builder.Services.AddSingleton<InMemoryUserStore>();
builder.Services.AddScoped<IJwtService, JwtService>();
//builder.Services.AddTransient<HttpClient>(); Hem http isteğinde hem de her ihtiyaç duyulduğunda instance alınan nesne.

//Eğer IRegister ile Mapster konfigürasyonu yapıldıysa:

// TypeAdapterConfig.GlobalSettings.Default.RequireDestinationMemberSource(true);
// TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductMappingConfig).Assembly);
//builder.Services.AddMapster();
//TypeAdapterConfig.GlobalSettings.Compile();


builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("MinimumAge18",builder=>builder
                                 .RequireAuthenticatedUser()
                                 .AddRequirements(new MinimumAgeRequirement(18)));
});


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

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(db);

    /*
      Amacımız, scalar arayüzünden token değerini göndererek, örneğin ürün ekleme işini yapabilmek.
      Önce OpenApi'nin Bearer'ı görmesi sonra da hangi endpoint'in [Authorize] ile engellendiğini yakalaması gerekir
    */

    app.MapOpenApi();
    app.MapScalarApiReference(config =>
    {
        config.Theme = ScalarTheme.Moon;
        config.AddPreferredSecuritySchemes(JwtBearerDefaults.AuthenticationScheme);
    });
}

app.Logger.LogInformation($"Varsayılan para birimi: {app.Configuration["ShopSettings:Curency"]}");
app.UseMiddleware<ExceptionHandlingMiddleware>();
//app.UseMiddleware<LoggingMiddleware>();
app.UseSerilogRequestLogging(option => 
        option.EnrichDiagnosticContext = (diagnosticContext, httpContext) 
                                       => diagnosticContext.Set("UserId", httpContext.User.FindFirst("sub")?.Value));
//ikinci
app.UseMiddleware<RequestTimingMiddleware>();

//üçüncü

app.UseAuthentication();
app.UseAuthorization();


app.MapGet("/ping", () => Results.Ok(new { message = "Uygulama ayakta!" }));
app.MapControllers();



app.Run();


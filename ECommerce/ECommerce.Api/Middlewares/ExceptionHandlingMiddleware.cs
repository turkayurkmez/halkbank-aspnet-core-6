using System;
using ECommerce.Application.Feature.Products.Queries.GetProduct;
using FluentValidation;
using Microsoft.CodeAnalysis;

namespace ECommerce.Api.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IWebHostEnvironment environment)
{

    public async Task InvokeAsync(HttpContext httpContext)
    {
        //Uygulamanın herhangi bir yerinde bir Exception throw edildiğinde, bu middleware yakalayacak ve gereken işlemleri yapacak:

        try
        {
            //sonraki middleware ve endpoint'leri try içine aldık:
            await next(httpContext);
        }     
        catch (Exception ex)
        {      

            if (httpContext.Response.HasStarted)
            {
                throw;
            }

            await WriteProblemAsync(httpContext, ex);

        }
    }

    private async Task WriteProblemAsync(HttpContext context, Exception ex)
    {
        var instance = context.Request.Path.Value;
        var extensions = new Dictionary<string, object?>
        {
            ["traceId"] = System.Diagnostics.Activity.Current?.Id ?? context.TraceIdentifier
        };

        IResult result;

        switch (ex)
        {
            case ValidationException validation:
                var errors = validation.Errors.GroupBy(e => e.PropertyName)
                                 .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                logger.LogWarning("Doğrulama hatası! {ErrorsCount} hata ", validation.Errors.Count());
                result = Results.ValidationProblem(errors,
                                                   title: "Doğrulama hatası",
                                                   instance: instance,
                                                   statusCode: StatusCodes.Status400BadRequest,
                                                   extensions: extensions);             

                break;
            case NotFoundException notFound:
                logger.LogWarning(notFound.Message);
                result = Results.NotFound(new {message = notFound.Message });
                break;
            default:
                logger.LogError("İşlenmeyen bir hata meydana geldi...{Method} {Path}",context.Request.Method, context.Request.Path);
                var detail = environment.IsDevelopment() ? $"{ex.GetType().Name}: {ex.Message}" : null;
                result = Results.Problem(detail: detail,
                                         instance:instance,
                                         statusCode:StatusCodes.Status500InternalServerError,
                                         extensions:extensions
                                         );
                break;
        }

        await result.ExecuteAsync(context);


    }


}
